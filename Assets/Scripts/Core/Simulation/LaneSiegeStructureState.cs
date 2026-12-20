using System;

namespace MOBA.Core.Simulation
{
    public enum LaneSiegeStructureKind
    {
        Tower,
        Core
    }

    public sealed class LaneSiegeStructureState
    {
        public LaneSiegeStructureKind Kind { get; }
        public float MaxHealth { get; }
        public float CurrentHealth { get; private set; }
        public bool IsDestroyed => CurrentHealth <= 0f;

        public LaneSiegeStructureState(LaneSiegeStructureKind kind, float maxHealth)
        {
            if (kind != LaneSiegeStructureKind.Tower && kind != LaneSiegeStructureKind.Core)
                throw new ArgumentOutOfRangeException(nameof(kind));
            if (float.IsNaN(maxHealth) || float.IsInfinity(maxHealth) || maxHealth <= 0f)
                throw new ArgumentOutOfRangeException(nameof(maxHealth));

            Kind = kind;
            MaxHealth = maxHealth;
            CurrentHealth = maxHealth;
        }
    }
}
