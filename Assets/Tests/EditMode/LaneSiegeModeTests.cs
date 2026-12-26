using System;
using System.Reflection;
using MOBA.Core.Definitions;
using MOBA.Core.Infrastructure;
using MOBA.Core.Simulation;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeModeTests
    {
        private GameObject _mapRoot;
        private GameObject _modeRoot;
        private GameObject _matchRoot;
        private LaneSiegeMapLayout _layout;
        private LaneSiegeMode _mode;
        private MatchManager _match;
        private LaneSiegeRulesDefinition _rules;

        [SetUp]
        public void SetUp()
        {
            _mapRoot = new GameObject("Map");
            _layout = _mapRoot.AddComponent<LaneSiegeMapLayout>();
            Configure(_layout.Blue, 0f);
            Configure(_layout.Red, 10f);
            _modeRoot = new GameObject("Mode");
            _mode = _modeRoot.AddComponent<LaneSiegeMode>();
            _matchRoot = new GameObject("Match");
            _match = _matchRoot.AddComponent<MatchManager>();
            typeof(MatchManager).GetMethod("ChangeState", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(_match, new object[] { MatchState.Active });
            _rules = ScriptableObject.CreateInstance<LaneSiegeRulesDefinition>();
        }

        [TearDown]
        public void TearDown()
        {
            if (_modeRoot != null) Object.DestroyImmediate(_modeRoot);
            Object.DestroyImmediate(_mapRoot);
            Object.DestroyImmediate(_matchRoot);
            Object.DestroyImmediate(_rules);
        }

        [TestCase("rules")]
        [TestCase("layout")]
        [TestCase("match")]
        [TestCase("invalidRules")]
        [TestCase("invalidLayout")]
        public void InvalidSetupLeavesNoStructuresAndAllowsRetry(string invalid)
        {
            float health = _rules.CoreHealth;
            Transform core = _layout.Red.Core;
            if (invalid == "invalidRules") _rules.CoreHealth = float.NaN;
            if (invalid == "invalidLayout") _layout.Red.Core = null;

            Assert.Throws<ArgumentException>(() => _mode.Initialize(
                invalid == "rules" ? null : _rules,
                invalid == "layout" ? null : _layout,
                invalid == "match" ? null : _match));
            Assert.IsFalse(_mode.IsInitialized);
            Assert.IsEmpty(_mapRoot.GetComponentsInChildren<LaneSiegeStructureController>());

            _rules.CoreHealth = health;
            _layout.Red.Core = core;
            _mode.Initialize(_rules, _layout, _match);
            Assert.IsTrue(_mode.IsInitialized);
            Assert.That(_mapRoot.GetComponentsInChildren<LaneSiegeStructureController>().Length, Is.EqualTo(4));
        }

        [Test]
        public void ReinitializationRejectsBeforeResettingDamagedStructures()
        {
            _mode.Initialize(_rules, _layout, _match);
            var tower = _layout.Blue.Tower.GetComponent<LaneSiegeStructureController>();
            tower.TakeDamage(10f);
            float health = tower.State.CurrentHealth;

            Assert.Throws<InvalidOperationException>(() => _mode.Initialize(_rules, _layout, _match));
            Assert.That(tower.State.CurrentHealth, Is.EqualTo(health));
            Assert.That(_mapRoot.GetComponentsInChildren<LaneSiegeStructureController>().Length, Is.EqualTo(4));
        }

        [Test]
        public void DestroyingModeUnsubscribesWhileMapRemainsAlive()
        {
            _mode.Initialize(_rules, _layout, _match);
            var tower = _layout.Red.Tower.GetComponent<LaneSiegeStructureController>();
            var core = _layout.Red.Core.GetComponent<LaneSiegeStructureController>();
            // Invoke teardown explicitly because EditMode does not run every MonoBehaviour callback.
            typeof(LaneSiegeMode).GetMethod("OnDestroy", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(_mode, null);
            Assert.IsFalse(_mode.IsInitialized);
            Object.DestroyImmediate(_modeRoot);
            _modeRoot = null;

            tower.TakeDamage(_rules.TowerHealth);
            core.TakeDamage(_rules.CoreHealth);
            Assert.IsTrue(core.State.IsDestroyed);
            Assert.That(_match.CurrentState, Is.EqualTo(MatchState.Active));
            Assert.IsFalse(_match.WinnerKnown);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void ReadinessWaitsForEitherStartupOrderAndInitializesOnce(bool mapFirst)
        {
            Assert.IsFalse(_mode.TryInitializeWhenReady(_rules,
                mapFirst ? _layout : null, mapFirst ? null : _match));
            Assert.IsFalse(_mode.IsInitialized);
            Assert.IsEmpty(_mapRoot.GetComponentsInChildren<LaneSiegeStructureController>());
            Assert.IsTrue(_mode.TryInitializeWhenReady(_rules, _layout, _match));
            var tower = _layout.Blue.Tower.GetComponent<LaneSiegeStructureController>();
            tower.TakeDamage(10f);
            float health = tower.State.CurrentHealth;
            Assert.IsTrue(_mode.TryInitializeWhenReady(_rules, _layout, _match));
            Assert.That(tower.State.CurrentHealth, Is.EqualTo(health));
            Assert.That(_mapRoot.GetComponentsInChildren<LaneSiegeStructureController>().Length, Is.EqualTo(4));
        }

        [Test]
        public void ReadinessRejectsInvalidLoadedLayout()
        {
            _layout.Red.Core = null;
            Assert.Throws<ArgumentException>(() =>
                _mode.TryInitializeWhenReady(_rules, _layout, _match));
            Assert.IsFalse(_mode.IsInitialized);
            Assert.IsEmpty(_mapRoot.GetComponentsInChildren<LaneSiegeStructureController>());
        }

        private void Configure(LaneSiegeMapLayout.TeamLane lane, float start)
        {
            lane.Base = Anchor(start);
            lane.CreepSpawn = Anchor(start + 1);
            lane.Tower = Anchor(start + 2);
            lane.Core = Anchor(start + 3);
            lane.Waypoints = new[] { lane.CreepSpawn, lane.Tower };
        }

        private Transform Anchor(float x)
        {
            var go = new GameObject("Anchor");
            go.transform.SetParent(_mapRoot.transform);
            go.transform.localPosition = new Vector3(x, 0f, 0f);
            return go.transform;
        }
    }
}
