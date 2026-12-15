using MOBA.Core.Infrastructure;
using MOBA.Core.Simulation;
using MOBA.Core.Simulation.AI;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class BrawlBallModeTests
    {
        private GameObject _modeObject;
        private GameObject _ballObject;
        private GameObject _goalObject;

        [TearDown]
        public void TearDown()
        {
            ServiceProvider.Unregister<IAIGameModeMacroStateProvider>();
            ServiceProvider.Unregister<IAIRuntimeObjectiveProvider>();

            if (_ballObject != null)
                Object.DestroyImmediate(_ballObject);

            if (_goalObject != null)
                Object.DestroyImmediate(_goalObject);

            if (_modeObject != null)
                Object.DestroyImmediate(_modeObject);
        }

        [Test]
        public void RuntimeObjective_UsesRegisteredLooseBallPosition()
        {
            BrawlBallMode mode = CreateMode();
            BrawlBallController ball = CreateBall(new Vector3(3f, 0.42f, -2f));

            mode.RegisterBall(ball);

            bool found = mode.TryGetRuntimeObjective(
                TeamType.Blue,
                AIObjectiveType.Ball,
                Vector3.zero,
                out AIObjectiveCandidate objective);

            Assert.IsTrue(found);
            Assert.AreEqual(AIObjectiveType.Ball, objective.ObjectiveType);
            Assert.AreEqual(ball.CurrentPosition, objective.Position);
            Assert.AreEqual(AIObjectiveControlState.Neutral, objective.ControlState);
        }

        [Test]
        public void ObjectiveMemory_UsesBrawlBallInstance_WhenRuntimeProviderIsReplaced()
        {
            GameModeId previousMode = SceneSelection.SelectedMode;

            try
            {
                SceneSelection.SelectedMode = GameModeId.BrawlBall;
                BrawlBallMode mode = CreateMode();
                BrawlBallController ball = CreateBall(new Vector3(2f, 0.42f, 1.5f));
                mode.RegisterBall(ball);
                ServiceProvider.Register<IAIRuntimeObjectiveProvider>(
                    new EmptyRuntimeObjectiveProvider());

                var memory = new AIObjectiveMemory();

                bool found = memory.TryGetBestObjective(
                    Vector3.zero,
                    AIObjectiveType.Ball,
                    TeamType.Blue,
                    out AIObjectiveCandidate objective);

                Assert.IsTrue(found);
                Assert.AreEqual(AIObjectiveType.Ball, objective.ObjectiveType);
                Assert.AreEqual(ball.CurrentPosition, objective.Position);
                Assert.AreEqual("LooseBall", objective.Name);
            }
            finally
            {
                SceneSelection.SelectedMode = previousMode;
            }
        }

        [Test]
        public void RecordGoal_IncrementsScoreAndClearsCarrier()
        {
            BrawlBallMode mode = CreateMode();

            mode.RecordGoal(TeamType.Blue);

            Assert.AreEqual(1, mode.BlueGoals);
            Assert.AreEqual(0, mode.RedGoals);
            Assert.IsNull(mode.BallCarrier);
        }

        [Test]
        public void TryScoreGoalAt_RecordsRegisteredGoalZone()
        {
            BrawlBallMode mode = CreateMode();
            BrawlBallGoalController goal = CreateGoal(
                TeamType.Red,
                new Vector3(0f, 0f, 4f),
                new Vector3(4f, 1f, 2f));

            mode.RegisterGoal(goal);

            bool scored = mode.TryScoreGoalAt(
                new Vector3(0.5f, 0f, 4.25f),
                currentTick: 12u,
                out TeamType scoringTeam);

            Assert.IsTrue(scored);
            Assert.AreEqual(TeamType.Red, scoringTeam);
            Assert.AreEqual(0, mode.BlueGoals);
            Assert.AreEqual(1, mode.RedGoals);
        }

        [Test]
        public void TryScoreGoalAt_IgnoresBallOutsideGoalZone()
        {
            BrawlBallMode mode = CreateMode();
            BrawlBallGoalController goal = CreateGoal(
                TeamType.Blue,
                new Vector3(0f, 0f, 4f),
                new Vector3(4f, 1f, 2f));

            mode.RegisterGoal(goal);

            bool scored = mode.TryScoreGoalAt(
                new Vector3(0f, 0f, 1f),
                currentTick: 12u,
                out TeamType scoringTeam);

            Assert.IsFalse(scored);
            Assert.AreEqual(TeamType.Neutral, scoringTeam);
            Assert.AreEqual(0, mode.BlueGoals);
            Assert.AreEqual(0, mode.RedGoals);
        }

        [Test]
        public void AdvanceClockForDebug_StartsOvertime_WhenRegulationEndsTied()
        {
            BrawlBallMode mode = CreateMode();

            mode.AdvanceClockForDebug(mode.RegulationDurationSeconds + 0.1f);

            Assert.IsTrue(mode.IsOvertime);
            Assert.IsFalse(mode.IsMatchResolved);
            Assert.Greater(mode.OvertimeRemainingSeconds, 0f);
        }

        [Test]
        public void AdvanceClockForDebug_ResolvesLeader_WhenRegulationEndsUntied()
        {
            BrawlBallMode mode = CreateMode();
            mode.SetScoreForDebug(1, 0);

            mode.AdvanceClockForDebug(mode.RegulationDurationSeconds + 0.1f);

            Assert.IsFalse(mode.IsOvertime);
            Assert.IsTrue(mode.IsMatchResolved);
            Assert.AreEqual(TeamType.Blue, mode.ResolvedWinner);
        }

        [Test]
        public void AdvanceClockForDebug_ResolvesDraw_WhenOvertimeExpiresWithoutGoal()
        {
            BrawlBallMode mode = CreateMode();

            mode.AdvanceClockForDebug(mode.RegulationDurationSeconds + 0.1f);
            mode.AdvanceClockForDebug(mode.OvertimeDurationSeconds + 0.1f);

            Assert.IsTrue(mode.IsMatchResolved);
            Assert.IsTrue(mode.IsDrawResolved);
            Assert.AreEqual(TeamType.Neutral, mode.ResolvedWinner);
        }

        private BrawlBallMode CreateMode()
        {
            _modeObject = new GameObject("BrawlBallMode_Test");
            var mode = _modeObject.AddComponent<BrawlBallMode>();
            typeof(BrawlBallMode).GetMethod("Awake",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(mode, null);
            return mode;
        }

        private BrawlBallController CreateBall(Vector3 position)
        {
            _ballObject = new GameObject("BrawlBall_TestBall");
            _ballObject.transform.position = position;
            return _ballObject.AddComponent<BrawlBallController>();
        }

        private BrawlBallGoalController CreateGoal(
            TeamType scoringTeam,
            Vector3 position,
            Vector3 zoneSize)
        {
            _goalObject = new GameObject("BrawlBall_TestGoal");
            _goalObject.transform.position = position;
            BrawlBallGoalController goal = _goalObject.AddComponent<BrawlBallGoalController>();
            goal.ConfigureForDebug(scoringTeam, zoneSize);
            return goal;
        }

        private sealed class EmptyRuntimeObjectiveProvider : IAIRuntimeObjectiveProvider
        {
            public GameModeId ModeId => GameModeId.HotZone;

            public bool TryGetRuntimeObjective(
                TeamType team,
                AIObjectiveType preferredType,
                Vector3 selfPosition,
                out AIObjectiveCandidate objective)
            {
                objective = default;
                return false;
            }
        }
    }
}
