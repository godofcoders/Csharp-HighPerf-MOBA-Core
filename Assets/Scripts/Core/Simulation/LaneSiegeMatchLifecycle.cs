using System;
using MOBA.Core.Infrastructure;

namespace MOBA.Core.Simulation
{
    /// <summary>Match-owned coordinator. Dispose before releasing its structures.</summary>
    public sealed class LaneSiegeMatchLifecycle : IDisposable
    {
        private readonly LaneSiegeStructureController _blueCore;
        private readonly LaneSiegeStructureController _redCore;
        private readonly MatchManager _match;
        private bool _disposed;
        public TeamType Winner { get; private set; } = TeamType.Neutral;

        public LaneSiegeMatchLifecycle(
            MatchManager match,
            LaneSiegeStructureController blueTower, LaneSiegeStructureController blueCore,
            LaneSiegeStructureController redTower, LaneSiegeStructureController redCore)
        {
            Validate(blueTower, TeamType.Blue, LaneSiegeStructureKind.Tower);
            Validate(blueCore, TeamType.Blue, LaneSiegeStructureKind.Core);
            Validate(redTower, TeamType.Red, LaneSiegeStructureKind.Tower);
            Validate(redCore, TeamType.Red, LaneSiegeStructureKind.Core);
            _match = match;
            _blueCore = blueCore;
            _redCore = redCore;
            blueCore.SetProtectingTower(blueTower);
            redCore.SetProtectingTower(redTower);
            blueCore.Destroyed += OnCoreDestroyed;
            redCore.Destroyed += OnCoreDestroyed;
        }

        private static void Validate(LaneSiegeStructureController value, TeamType team, LaneSiegeStructureKind kind)
        {
            if (value == null || value.State == null || value.State.IsDestroyed ||
                value.Team != team || value.State.Kind != kind)
                throw new ArgumentException("Lifecycle requires four living, configured team structures.");
        }

        private void OnCoreDestroyed(LaneSiegeStructureController core)
        {
            if (_disposed || Winner != TeamType.Neutral)
                return;
            Winner = core == _blueCore ? TeamType.Red : TeamType.Blue;
            _match?.EndMatch(Winner);
        }

        public void Dispose()
        {
            if (_disposed)
                return;
            _disposed = true;
            if (_blueCore != null) _blueCore.Destroyed -= OnCoreDestroyed;
            if (_redCore != null) _redCore.Destroyed -= OnCoreDestroyed;
        }
    }
}
