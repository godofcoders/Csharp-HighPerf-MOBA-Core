using MOBA.Core.Definitions;
using MOBA.Core.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeAssetTests
    {
        [Test]
        public void AuthoredModePrefabReferencesValidRules()
        {
            var rules = AssetDatabase.LoadAssetAtPath<LaneSiegeRulesDefinition>(
                "Assets/Scriptables/GameModes/LaneSiegeRules.asset");
            Assert.IsNotNull(rules);
            Assert.IsTrue(rules.TryValidate(out string error), error);
            Assert.That(rules.TeamSize, Is.EqualTo(3));
            Assert.That(rules.CreepsPerWave, Is.EqualTo(3));
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/GameModes/Mode_LaneSiege.prefab");
            Assert.IsNotNull(prefab);
            var mode = prefab.GetComponent<LaneSiegeMode>();
            Assert.IsNotNull(mode);
            Assert.IsTrue(mode.enabled);
            Assert.AreSame(rules, new SerializedObject(mode).FindProperty("_rules").objectReferenceValue);
            Assert.IsFalse(mode.IsInitialized);
        }
    }
}
