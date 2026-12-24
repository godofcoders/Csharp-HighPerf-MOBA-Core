using System;
using MOBA.Core.Definitions;
using MOBA.Core.Infrastructure;
using UnityEngine;

namespace MOBA.Core.Simulation
{
    public sealed class LaneSiegeMode : MonoBehaviour
    {
        [SerializeField] private LaneSiegeRulesDefinition _rules;
        private LaneSiegeMatchLifecycle _lifecycle;
        public bool IsInitialized => _lifecycle != null;

        private void Start()
        {
            if (IsInitialized)
                return;
            var loader = FindFirstObjectByType<MapLoader>();
            var layout = loader != null && loader.SpawnedMapInstance != null
                ? loader.SpawnedMapInstance.GetComponent<LaneSiegeMapLayout>()
                : null;
            try
            {
                Initialize(_rules, layout, MatchManager.Instance);
            }
            catch (ArgumentException error)
            {
                Debug.LogError("[LaneSiege] " + error.Message, this);
                enabled = false;
            }
        }

        public void Initialize(LaneSiegeRulesDefinition rules, LaneSiegeMapLayout layout, MatchManager match)
        {
            if (IsInitialized)
                throw new InvalidOperationException("Lane Siege is already initialized.");
            if (rules == null || layout == null || match == null)
                throw new ArgumentException("Lane Siege requires rules, layout, and match manager.");
            if (!rules.TryValidate(out string error) || !layout.TryValidate(out error))
                throw new ArgumentException(error);

            var blueTower = Configure(layout.Blue.Tower, TeamType.Blue, LaneSiegeStructureKind.Tower, rules.TowerHealth);
            var blueCore = Configure(layout.Blue.Core, TeamType.Blue, LaneSiegeStructureKind.Core, rules.CoreHealth);
            var redTower = Configure(layout.Red.Tower, TeamType.Red, LaneSiegeStructureKind.Tower, rules.TowerHealth);
            var redCore = Configure(layout.Red.Core, TeamType.Red, LaneSiegeStructureKind.Core, rules.CoreHealth);
            _lifecycle = new LaneSiegeMatchLifecycle(match, blueTower, blueCore, redTower, redCore);
        }

        private static LaneSiegeStructureController Configure(Transform anchor, TeamType team,
            LaneSiegeStructureKind kind, float health)
        {
            var structure = anchor.GetComponent<LaneSiegeStructureController>();
            if (structure == null)
                structure = anchor.gameObject.AddComponent<LaneSiegeStructureController>();
            structure.Configure(team, kind, health);
            return structure;
        }

        private void OnDestroy()
        {
            _lifecycle?.Dispose();
            _lifecycle = null;
        }
    }
}
