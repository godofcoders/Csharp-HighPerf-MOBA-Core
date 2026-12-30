using System;
using UnityEngine;

namespace MOBA.Core.Definitions
{
    /// <summary>Authored references on the map prefab, in each team's advance order.</summary>
    public sealed class LaneSiegeMapLayout : MonoBehaviour
    {
        [Serializable]
        public sealed class TeamLane
        {
            public Transform Base;
            public Transform CreepSpawn;
            public Transform Tower;
            public Transform Core;
            public Transform[] Waypoints;

            internal bool TryValidate(Transform mapRoot, string team, out string error)
            {
                if (!Owned(Base, mapRoot) || !Owned(CreepSpawn, mapRoot) ||
                    !Owned(Tower, mapRoot) || !Owned(Core, mapRoot))
                {
                    error = team + " requires base, creep spawn, tower, and core references within the map.";
                    return false;
                }
                if (Base == CreepSpawn || Base == Tower || Base == Core ||
                    CreepSpawn == Tower || CreepSpawn == Core || Tower == Core)
                {
                    error = team + " anchors must be distinct transforms.";
                    return false;
                }
                if (Waypoints == null || Waypoints.Length < 2)
                {
                    error = team + " requires at least two ordered lane waypoints.";
                    return false;
                }
                for (int i = 0; i < Waypoints.Length; i++)
                {
                    if (!Owned(Waypoints[i], mapRoot))
                    {
                        error = team + " waypoint references must belong to the map.";
                        return false;
                    }
                    Vector3 position = Waypoints[i].position;
                    if (!Finite(position.x) || !Finite(position.y) || !Finite(position.z) ||
                        (i > 0 && (position - Waypoints[i - 1].position).sqrMagnitude < 0.0001f))
                    {
                        error = team + " waypoints must be finite and consecutive positions must differ.";
                        return false;
                    }
                }
                error = null;
                return true;
            }

            private static bool Owned(Transform value, Transform root)
            {
                if (value == null || !value.IsChildOf(root))
                    return false;
                Vector3 position = value.position;
                return Finite(position.x) && Finite(position.y) && Finite(position.z);
            }

            private static bool Finite(float value) =>
                !float.IsNaN(value) && !float.IsInfinity(value);
        }

        public TeamLane Blue = new TeamLane();
        public TeamLane Red = new TeamLane();

        public bool TryValidate(out string error)
        {
            if (Blue == null || Red == null)
            {
                error = "Both team lane definitions are required.";
                return false;
            }
            if (!Blue.TryValidate(transform, "Blue", out error) ||
                !Red.TryValidate(transform, "Red", out error))
                return false;

            Transform[] blueAnchors = { Blue.Base, Blue.CreepSpawn, Blue.Tower, Blue.Core };
            Transform[] redAnchors = { Red.Base, Red.CreepSpawn, Red.Tower, Red.Core };
            foreach (Transform blue in blueAnchors)
                foreach (Transform red in redAnchors)
                    if (blue == red)
                    {
                        error = "Team anchors must not be shared.";
                        return false;
                    }

            error = null;
            return true;
        }
    }
}
