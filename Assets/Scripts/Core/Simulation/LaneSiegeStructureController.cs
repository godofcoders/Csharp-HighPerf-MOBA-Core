using System;
using MOBA.Core.Infrastructure;
using UnityEngine;

namespace MOBA.Core.Simulation
{
    public sealed class LaneSiegeStructureController : MonoBehaviour, ISpatialEntity
    {
        private SpatialGrid _grid;
        private CapsuleCollider _hitCollider;
        private LaneSiegeStructureController _protectingTower;
        public bool IsProtected => State != null && State.Kind == LaneSiegeStructureKind.Core &&
            (_protectingTower == null || _protectingTower.State == null || !_protectingTower.State.IsDestroyed);

        public void SetProtectingTower(LaneSiegeStructureController tower)
        {
            if (State == null || State.Kind != LaneSiegeStructureKind.Core ||
                tower == null || tower == this || tower.State == null ||
                tower.State.Kind != LaneSiegeStructureKind.Tower || tower.Team != Team)
                throw new ArgumentException("Core protection requires a configured same-team tower.", nameof(tower));
            _protectingTower = tower;
        }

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
            _protectingTower = null;
            Team = team;
            State = state;
            if (_hitCollider == null)
                _hitCollider = gameObject.AddComponent<CapsuleCollider>();
            _hitCollider.radius = CollisionRadius;
            _hitCollider.height = CollisionRadius * 2f;
            _hitCollider.center = Vector3.up * CollisionRadius;
            _hitCollider.isTrigger = false;
            _hitCollider.enabled = isActiveAndEnabled;
            Register();
        }

        private void OnEnable()
        {
            if (_hitCollider != null)
                _hitCollider.enabled = State != null && !State.IsDestroyed;
            Register();
        }
        private void Start() => Register();
        private void OnDisable()
        {
            if (_hitCollider != null)
                _hitCollider.enabled = false;
            Unregister();
        }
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
            if (State == null || IsProtected || !isActiveAndEnabled ||
                !MatchStateUtility.IsCombatResolutionOpen())
                return;
            if (!State.ApplyDamage(amount))
                return;
            Unregister();
            if (_hitCollider != null)
                _hitCollider.enabled = false;
            Destroyed?.Invoke(this);
        }
    }
}
