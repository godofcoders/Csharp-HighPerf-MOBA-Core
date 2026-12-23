using MOBA.Core.Simulation;
using MOBA.Core.Infrastructure;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeMatchLifecycleTests
    {
        [Test]
        public void TowerDeathUnlocksCoreAndFirstCoreDeathDeterminesWinner()
        {
            var root = new GameObject("Structures");
            try
            {
                var match = root.AddComponent<MatchManager>();
                typeof(MatchManager).GetMethod("ChangeState",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .Invoke(match, new object[] { MatchState.Active });
                var bt = Make(root, TeamType.Blue, LaneSiegeStructureKind.Tower);
                var bc = Make(root, TeamType.Blue, LaneSiegeStructureKind.Core);
                var rt = Make(root, TeamType.Red, LaneSiegeStructureKind.Tower);
                var rc = Make(root, TeamType.Red, LaneSiegeStructureKind.Core);
                using (var lifecycle = new LaneSiegeMatchLifecycle(match, bt, bc, rt, rc))
                {
                    rc.TakeDamage(100f);
                    Assert.That(rc.State.CurrentHealth, Is.EqualTo(100f));
                    Assert.IsTrue(rc.IsProtected);
                    rt.TakeDamage(100f);
                    Assert.IsFalse(rc.IsProtected);
                    Assert.That(lifecycle.Winner, Is.EqualTo(TeamType.Neutral));
                    rc.TakeDamage(100f);
                    Assert.That(lifecycle.Winner, Is.EqualTo(TeamType.Blue));
                    Assert.That(match.CurrentState, Is.EqualTo(MatchState.Ended));
                    Assert.That(match.Winner, Is.EqualTo(TeamType.Blue));
                    bt.TakeDamage(100f);
                    bc.TakeDamage(100f);
                    Assert.That(lifecycle.Winner, Is.EqualTo(TeamType.Blue));
                }
            }
            finally { Object.DestroyImmediate(root); }
        }

        private static LaneSiegeStructureController Make(GameObject root, TeamType team, LaneSiegeStructureKind kind)
        {
            var go = new GameObject(kind.ToString());
            go.transform.SetParent(root.transform);
            var structure = go.AddComponent<LaneSiegeStructureController>();
            structure.Configure(team, kind, 100f);
            return structure;
        }
    }
}
