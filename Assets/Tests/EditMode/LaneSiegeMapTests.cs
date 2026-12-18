using MOBA.Core.Definitions;
using MOBA.Core.Infrastructure;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class LaneSiegeMapTests
    {
        [Test]
        public void MapRequiresCompatibilityPrefabAndCompleteTeamRoutes()
        {
            var map = ScriptableObject.CreateInstance<MapDefinition>();
            var root = new GameObject("LaneMap");
            var outside = new GameObject("Outside");
            try
            {
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                map.SupportedModes = new[] { GameModeId.LaneSiege };
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                map.MapPrefab = root;
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                var layout = root.AddComponent<LaneSiegeMapLayout>();
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                Configure(layout.Blue, root.transform, 0f);
                Configure(layout.Red, root.transform, 10f);
                Assert.IsTrue(map.TryValidateLaneSiege(out string error), error);

                Transform valid = layout.Red.Tower;
                layout.Red.Tower = layout.Blue.Tower;
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                layout.Red.Tower = outside.transform;
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                layout.Red.Tower = valid;

                Transform point = layout.Blue.Waypoints[1];
                layout.Blue.Waypoints[1] = layout.Blue.Waypoints[0];
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                layout.Blue.Waypoints[1] = null;
                Assert.IsFalse(map.TryValidateLaneSiege(out _));
                layout.Blue.Waypoints[1] = point;
                Assert.IsTrue(map.TryValidateLaneSiege(out error), error);
            }
            finally
            {
                Object.DestroyImmediate(root);
                Object.DestroyImmediate(outside);
                Object.DestroyImmediate(map);
            }
        }

        private static void Configure(LaneSiegeMapLayout.TeamLane lane, Transform root, float start)
        {
            lane.Base = Anchor(root, start);
            lane.CreepSpawn = Anchor(root, start + 1);
            lane.Tower = Anchor(root, start + 2);
            lane.Core = Anchor(root, start + 3);
            lane.Waypoints = new[] { lane.CreepSpawn, lane.Tower };
        }

        private static Transform Anchor(Transform root, float x)
        {
            var go = new GameObject("Anchor");
            go.transform.SetParent(root, false);
            go.transform.localPosition = new Vector3(x, 0, 0);
            return go.transform;
        }
    }
}
