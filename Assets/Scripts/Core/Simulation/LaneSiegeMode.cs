using System;
using System.Collections;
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

        private IEnumerator Start()
        {
            if (IsInitialized)
                yield break;
            if (_rules == null || !_rules.TryValidate(out _))
            {
                Debug.LogError("[LaneSiege] Valid authored rules are required.", this);
                yield break;
            }

            MapLoader loader = null;
            while (!IsInitialized)
            {
                if (loader == null)
                    loader = FindFirstObjectByType<MapLoader>();
                GameObject map = loader != null ? loader.SpawnedMapInstance : null;
                MatchManager match = MatchManager.Instance;
                if (map == null || match == null)
                {
                    yield return null;
                    continue;
                }

                var layout = map.GetComponent<LaneSiegeMapLayout>();
                if (layout == null)
                {
                    Debug.LogError("[LaneSiege] Loaded map requires a LaneSiegeMapLayout.", this);
                    yield break;
                }
                try
                {
                    TryInitializeWhenReady(_rules, layout, match);
                }
                catch (ArgumentException error)
                {
                    Debug.LogError("[LaneSiege] " + error.Message, this);
                    yield break;
                }
            }
        }

        /// <summary>Missing dependencies can be retried. Invalid authored data throws.</summary>
        public bool TryInitializeWhenReady(LaneSiegeRulesDefinition rules,
            LaneSiegeMapLayout layout, MatchManager match)
        {
            if (IsInitialized)
                return true;
            if (rules == null || layout == null || match == null)
                return false;
            Initialize(rules, layout, match);
            return true;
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
