using System;
using MOBA.Core.Simulation;
using NUnit.Framework;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeStructureStateTests
    {
        [TestCase(LaneSiegeStructureKind.Tower)]
        [TestCase(LaneSiegeStructureKind.Core)]
        public void DamageClampsHealthAndReportsDeathOnce(LaneSiegeStructureKind kind)
        {
            var state = new LaneSiegeStructureState(kind, 100f);
            Assert.That(state.Kind, Is.EqualTo(kind));
            Assert.That(state.MaxHealth, Is.EqualTo(100f));
            foreach (float invalid in new[] { 0f, -1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity })
            {
                Assert.IsFalse(state.ApplyDamage(invalid));
                Assert.That(state.CurrentHealth, Is.EqualTo(100f));
                Assert.Throws<ArgumentOutOfRangeException>(() => new LaneSiegeStructureState(kind, invalid));
            }
            Assert.IsFalse(state.ApplyDamage(25f));
            Assert.That(state.CurrentHealth, Is.EqualTo(75f));
            Assert.IsTrue(state.ApplyDamage(100f));
            Assert.That(state.CurrentHealth, Is.Zero);
            Assert.IsTrue(state.IsDestroyed);
            Assert.IsFalse(state.ApplyDamage(1f));
        }
    }
}
