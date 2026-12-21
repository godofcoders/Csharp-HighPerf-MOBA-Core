using MOBA.Core.Infrastructure;
using MOBA.Core.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeStructureControllerTests
    {
        [Test]
        public void FatalDamageUnregistersAndNotifiesOnce()
        {
            var go = new GameObject("Tower");
            try
            {
                var tower = go.AddComponent<LaneSiegeStructureController>();
                tower.Configure(TeamType.Blue, LaneSiegeStructureKind.Tower, 100f);
                Assert.AreSame(tower, CombatRegistry.GetEntity(tower.EntityID));
                int deaths = 0;
                tower.Destroyed += _ => deaths++;
                tower.TakeDamage(150f);
                tower.TakeDamage(150f);
                Assert.That(deaths, Is.EqualTo(1));
                Assert.IsNull(CombatRegistry.GetEntity(tower.EntityID));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
