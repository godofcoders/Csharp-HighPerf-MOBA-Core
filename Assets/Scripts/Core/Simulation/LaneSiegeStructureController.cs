using System;
using MOBA.Core.Infrastructure;
using UnityEngine;

namespace MOBA.Core.Simulation
{
    public sealed class LaneSiegeStructureController : MonoBehaviour, ISpatialEntity
    {
        private SpatialGrid _grid;
        public LaneSiegeStructureState State { get; private set; }
        public TeamType Team { get; private set; }
        public int EntityID => gameObject.GetInstanceID();
        public Vector3 Position => transform.position;
        public float CollisionRadius => 1f;
        public event Action<LaneSiegeStructureController> Destroyed;

        public void Configure(TeamType team, LaneSiegeStructureKind kind, float health)
        {
            if (team != TeamType.Blue && team != TeamType.Red)
                throw new ArgumentOutOfRangeException(nameof(team));
            var state = new LaneSiegeStructureState(kind, health);
            Unregister();
            Team = team;
            State = state;
            Register();
        }

        private void OnEnable() => Register();
        private void Start() => Register();
        private void OnDisable() => Unregister();
        private void OnDestroy() => Unregister();

        private void Register()
        {
            if (State == null || State.IsDestroyed || !isActiveAndEnabled)
                return;
            CombatRegistry.Register(this);
            SpatialGrid grid = SimulationClock.Grid;
            if (_grid == grid)
                return;
            _grid?.Remove(this, Position);
            _grid = grid;
            _grid?.Add(this);
        }

        private void Unregister()
        {
            _grid?.Remove(this, Position);
            _grid = null;
            CombatRegistry.Unregister(this);
        }

        public void TakeDamage(float amount)
        {
            if (State == null || !isActiveAndEnabled ||
                !MatchStateUtility.IsCombatResolutionOpen())
                return;
            if (!State.ApplyDamage(amount))
                return;
            Unregister();
            Destroyed?.Invoke(this);
        }
    }
}
