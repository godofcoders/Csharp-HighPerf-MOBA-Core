# Lane Siege implementation plan

Started 2026-12-16. Working name: Lane Siege.

## First playable version

Build a two-team, single-lane match using existing brawlers and combat.
Each team has a creep spawn, one tower, and a core. Creeps spawn in waves,
follow authored waypoints, fight opposing units, and advance toward structures.
Destroying the enemy core ends the match. The core is protected until its tower
falls. Brawlers respawn at their team's base.

Initial scope assumptions are one lane, three brawlers per team, and one melee
creep type. Keep wave size, interval, rewards, structure stats, and respawn
delay authored in mode data. Choose initial tuning during implementation and
record it with the corresponding commit.

Farming means receiving gold for the killing hit on an enemy creep. Attribute
projectile and damage-over-time kills through the existing damage source.
Award each death once. Store gold in match state and show it in the HUD.
The first slice includes a repeatable attack-damage upgrade purchased at the
team base, so farming has a usable reward. Towers and cores give no gold in
this slice. Brawler progression starts from the existing selected loadout.

## Integration points

- Add a new explicit GameModeId value after existing serialized values.
- Use GameModeDefinition, GameModeCatalog, and GameModeLoader for mode loading.
- Author a compatible MapDefinition and team spawn sets.
- Use SimulationTiming and SimulationRegistry for wave, attack, and respawn
  deadlines. Presentation consumes simulation events.
- Reuse IDamageService, spatial registration, team relationships, and projectile
  services where their contracts support creeps and structures. Trace
  brawler-only assumptions before generalizing each caller.
- Route victory through MatchManager and the existing results flow.
- Implement IAIRuntimeObjectiveProvider and IAIGameModeMacroStateProvider for
  tower/core objectives and lane pressure when bot support is introduced.

## Daily commit sequence

Each row is a dependency-ordered work item sized for a focused commit.
Split a row if implementation grows. Run relevant tests for each change and
the complete EditMode suite before finishing a session.

| Order | Deliverable | Completion check |
|---|---|---|
| 0 | Plan and integration setup | This plan is committed. |
| 1 | Mode identity and authored rules | Existing enum IDs preserved. Rules reject invalid intervals and stats. |
| 2 | Lane map contracts | Validate team bases, ordered waypoints, tower/core locations, and mode compatibility. |
| 3 | Structure state and damage | Towers and cores register spatially, accept enemy damage, and die once. |
| 4 | Mode lifecycle and victory | Tower unlocks core. Core death ends match exactly once. Timers stop on match end. |
| 5 | Creep state and pool lifecycle | Spawn, register, die, unregister, and reuse without stale targets or rewards. |
| 6 | Tick-driven waves and lane movement | Both teams spawn on configured ticks and traverse opposite waypoint routes. |
| 7 | Creep combat | Deterministic nearest-valid targeting, attack range, cadence, and damage. |
| 8 | Tower combat | Target enemy creeps before brawlers. Stable tie-breaking, valid range, and target loss. |
| 9 | Farming ledger | Last-hit ownership awards gold once, including delayed damage and simultaneous deaths. |
| 10 | Base upgrade purchase | Validate location, balance, cost, upgrade effect, and respawn persistence. |
| 11 | Respawn and teardown | Reuse match flow. Clear waves, units, ledger, subscriptions, and pooled references. |
| 12 | Selection and HUD | Select the mode and map. Show core/tower health, gold, upgrade cost, and wave timing. |
| 13 | Basic bot integration | Bots follow the lane, fight creeps, attack unlocked structures, and defend their base. |
| 14 | End-to-end validation | Farm, buy, break tower, destroy core, respawn, restart match, and inspect results. |

Today's single commit contains the plan. The next session starts at order 1.

## Performance and correctness constraints

Use compact value-type state where ownership permits, stable entity IDs for
targets and rewards, reusable query buffers, and pooled creep presentation.
Keep movement on lane waypoints so every creep does not request an A* path.
Bound target scans by range and stagger reacquisition across ticks. Document
capacity growth and release pooled target references on return.

Preserve deterministic combat order. Check callbacks that can destroy or
unregister a unit during iteration. A pooled creep needs a spawn generation
or equivalent identity rule so delayed hits cannot affect a later occupant.
Keep compatibility with the existing brawler attack and target-selection paths.

Validate player and bot attacks against all new entity kinds. Check melee,
projectiles, AoE, status effects, target disappearance, and match-end damage.
Maintain the existing EditMode suite, which most recently passed 850 tests.
Add focused lifecycle and economy tests as those systems become available.
Use PlayMode checks for scene loading, pooling, UI, and a complete match.
Performance measurements remain deferred under the existing performance plan.

## Later versions

After the single-lane match is playable, choose the next increment from
multiple creep types, experience and leveling, more towers and lanes, richer
items/shop, jungle camps, tower aggro rules, fog of war, and stronger bot
macro behavior. Each increment gets its own scope and acceptance checks.
