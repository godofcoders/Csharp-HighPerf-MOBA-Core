using MOBA.Core.Infrastructure;
using MOBA.Core.Simulation;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeStructureControllerTests
    {
        [Test]
        public void StructureReusesHitColliderAndDisablesItOnDeath()
        {
            var go = new GameObject("Tower");
            try
            {
                var tower = go.AddComponent<LaneSiegeStructureController>();
                tower.Configure(TeamType.Blue, LaneSiegeStructureKind.Tower, 100f);
                var hit = go.GetComponent<CapsuleCollider>();
                Assert.IsNotNull(hit);
                Assert.IsFalse(hit.isTrigger);
                Assert.That(hit.radius, Is.EqualTo(tower.CollisionRadius));
                var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                typeof(LaneSiegeStructureController).GetMethod("OnDisable", flags).Invoke(tower, null);
                Assert.IsFalse(hit.enabled);
                Assert.IsNull(CombatRegistry.GetEntity(tower.EntityID));
                typeof(LaneSiegeStructureController).GetMethod("OnEnable", flags).Invoke(tower, null);
                Assert.IsTrue(hit.enabled);
                Assert.AreSame(tower, CombatRegistry.GetEntity(tower.EntityID));
                tower.TakeDamage(100f);
                Assert.IsFalse(hit.enabled);
                typeof(LaneSiegeStructureController).GetMethod("OnEnable", flags).Invoke(tower, null);
                Assert.IsFalse(hit.enabled);
                tower.Configure(TeamType.Blue, LaneSiegeStructureKind.Tower, 100f);
                Assert.IsTrue(hit.enabled);
                Assert.That(go.GetComponents<CapsuleCollider>().Length, Is.EqualTo(1));
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }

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
