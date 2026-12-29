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
        public void CatalogsResolveLaneSiegeModeAndCompatibleMap()
        {
            var modes = AssetDatabase.LoadAssetAtPath<GameModeCatalog>(
                "Assets/Scriptables/GameModes/GameModeCatalog.asset");
            var maps = AssetDatabase.LoadAssetAtPath<MapCatalog>(
                "Assets/Scriptables/Maps/MapCatalog.asset");
            var mode = modes.Find(MOBA.Core.Infrastructure.GameModeId.LaneSiege);
            Assert.IsNotNull(mode);
            Assert.IsNotNull(mode.ModePrefab.GetComponent<LaneSiegeMode>());
            var choices = maps.GetMapsForMode(MOBA.Core.Infrastructure.GameModeId.LaneSiege);
            Assert.That(choices.Count, Is.EqualTo(1));
            Assert.IsTrue(choices[0].TryValidateLaneSiege(out string error), error);
            CollectionAssert.DoesNotContain(
                maps.GetMapsForMode(MOBA.Core.Infrastructure.GameModeId.GemGrab), choices[0]);
        }

        [Test]
        public void AuthoredLaneMapHasValidLayoutAndBothTeamSpawns()
        {
            var map = AssetDatabase.LoadAssetAtPath<MapDefinition>(
                "Assets/Scriptables/Maps/LaneSiege_FirstLane.asset");
            Assert.IsNotNull(map);
            Assert.IsTrue(map.TryValidateLaneSiege(out string error), error);
            var layout = map.MapPrefab.GetComponent<LaneSiegeMapLayout>();
            Assert.Less(layout.Blue.Base.position.z, layout.Red.Base.position.z);
            Assert.Less(layout.Blue.Waypoints[0].position.z,
                layout.Blue.Waypoints[layout.Blue.Waypoints.Length - 1].position.z);
            Assert.Greater(layout.Red.Waypoints[0].position.z,
                layout.Red.Waypoints[layout.Red.Waypoints.Length - 1].position.z);
            var markers = map.MapPrefab.GetComponentsInChildren<MOBA.Core.Infrastructure.SpawnPointMarker>();
            int blue = 0, red = 0;
            foreach (var marker in markers)
            {
                if (marker.Team == MOBA.Core.Simulation.TeamType.Blue) blue++;
                if (marker.Team == MOBA.Core.Simulation.TeamType.Red) red++;
            }
            Assert.That(blue, Is.EqualTo(3));
            Assert.That(red, Is.EqualTo(3));
            Assert.IsNotNull(map.MapPrefab.transform.Find("Ground").GetComponent<Collider>());
        }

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
