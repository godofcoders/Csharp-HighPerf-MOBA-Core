using MOBA.Core.Definitions;
using MOBA.Core.Infrastructure;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeRulesTests
    {
        [Test]
        public void ModeIdsPreserveSerializedValues()
        {
            Assert.That((int)GameModeId.GemGrab, Is.EqualTo(0));
            Assert.That((int)GameModeId.Knockout, Is.EqualTo(1));
            Assert.That((int)GameModeId.BrawlBall, Is.EqualTo(2));
            Assert.That((int)GameModeId.HotZone, Is.EqualTo(3));
            Assert.That((int)GameModeId.SoloShowdown, Is.EqualTo(4));
            Assert.That((int)GameModeId.LaneSiege, Is.EqualTo(5));
        }

        [Test]
        public void DefaultsAreValidAndEveryNumericFieldRejectsInvalidValues()
        {
            var rules = ScriptableObject.CreateInstance<LaneSiegeRulesDefinition>();
            try
            {
                Assert.IsTrue(rules.TryValidate(out _));
                foreach (var field in typeof(LaneSiegeRulesDefinition).GetFields())
                {
                    if (field.FieldType != typeof(float) && field.FieldType != typeof(int))
                        continue;
                    object original = field.GetValue(rules);
                    object[] invalid = field.FieldType == typeof(float)
                        ? new object[] { 0f, -1f, float.NaN, float.PositiveInfinity, float.NegativeInfinity }
                        : new object[] { 0, -1 };
                    foreach (object value in invalid)
                    {
                        field.SetValue(rules, value);
                        Assert.IsFalse(rules.TryValidate(out string error), field.Name);
                        StringAssert.Contains(field.Name, error);
                    }
                    field.SetValue(rules, original);
                }
                Assert.IsTrue(rules.TryValidate(out _));
            }
            finally
            {
                Object.DestroyImmediate(rules);
            }
        }
    }
}
