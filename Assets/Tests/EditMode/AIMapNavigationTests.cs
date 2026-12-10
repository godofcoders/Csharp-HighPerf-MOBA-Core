using System.Collections.Generic;
using MOBA.Core.Simulation.AI;
using NUnit.Framework;
using UnityEngine;

namespace MOBA.Tests.EditMode
{
    public class AIMapNavigationTests
    {
        [Test]
        public void MapData_ReportsBushCoverAndChokepoints()
        {
            MapData map = MakeMap(3, 3, true);
            map.BushGrid[1, 1] = true;
            map.WalkabilityGrid[0, 1] = false;

            Vector2Int center = new Vector2Int(1, 1);

            Assert.IsTrue(map.IsBush(center));
            Assert.IsTrue(map.IsNearObstacle(center));
            Assert.IsFalse(map.IsChokepoint(center));

            MapData chokeMap = MakeMap(3, 3, false);
            chokeMap.WalkabilityGrid[1, 1] = true;
            chokeMap.WalkabilityGrid[1, 0] = true;
            chokeMap.WalkabilityGrid[1, 2] = true;

            Assert.IsTrue(chokeMap.IsChokepoint(center));
        }

        [Test]
        public void MapData_ReportsDesignerAuthoredSemanticCells()
        {
            MapData map = MakeMap(3, 3, true);
            Vector2Int center = new Vector2Int(1, 1);
            int zoneId = map.RegisterSemanticZone(
                "Mid Choke",
                AIMapSemanticTag.Lane | AIMapSemanticTag.Choke,
                AITeamLaneAssignment.Mid,
                1.25f);

            map.ApplySemanticZone(
                center,
                zoneId,
                AIMapSemanticTag.Lane | AIMapSemanticTag.Choke,
                AITeamLaneAssignment.Mid,
                1.25f);

            Assert.IsTrue(map.HasSemanticTag(center, AIMapSemanticTag.Lane));
            Assert.IsTrue(map.HasSemanticTag(center, AIMapSemanticTag.Choke));
            Assert.IsTrue(map.IsChokepoint(center));
            Assert.AreEqual("Mid Choke", map.GetSemanticZoneName(center));
            StringAssert.Contains("Mid", map.GetSemanticSummary(center));
        }

        [Test]
        public void AStarSolver_UsesDesignerSemanticCoverAndChokes()
        {
            MapData map = MakeMap(3, 3, true);
            int coverZoneId = map.RegisterSemanticZone(
                "Left Cover",
                AIMapSemanticTag.CoverCluster,
                AITeamLaneAssignment.Left,
                1f);
            int chokeZoneId = map.RegisterSemanticZone(
                "Right Choke",
                AIMapSemanticTag.Choke,
                AITeamLaneAssignment.Right,
                1f);

            map.ApplySemanticZone(
                new Vector2Int(1, 1),
                coverZoneId,
                AIMapSemanticTag.CoverCluster,
                AITeamLaneAssignment.Left,
                1f);
            map.ApplySemanticZone(
                new Vector2Int(2, 2),
                chokeZoneId,
                AIMapSemanticTag.Choke,
                AITeamLaneAssignment.Right,
                1f);

            AStarSolver solver = new AStarSolver(map);

            Assert.IsTrue(solver.IsNearObstacle(new Vector2Int(1, 1)));
            Assert.IsTrue(solver.IsChokepoint(new Vector2Int(2, 2)));
            StringAssert.Contains("Left Cover", solver.GetSemanticSummary(new Vector2Int(1, 1)));
        }

        [Test]
        public void AStarSolver_DoesNotCutDiagonalThroughBlockedCorners()
        {
            MapData map = MakeMap(2, 2, true);
            map.WalkabilityGrid[1, 0] = false;
            map.WalkabilityGrid[0, 1] = false;

            AStarSolver solver = new AStarSolver(map);

            Assert.IsNull(solver.FindPath(0, 0, 1, 1));
        }

        [Test]
        public void AStarSolver_EqualCostRoutesKeepNeighborInsertionOrder()
        {
            MapData map = MakeMap(3, 2, true);
            AStarSolver solver = new AStarSolver(map);

            // Straight then diagonal and diagonal then straight both cost 24.
            var path = solver.FindPath(0, 0, 2, 1);

            Assert.That(path.Count, Is.EqualTo(2));
            Assert.That(new Vector2Int(path[0].X, path[0].Y), Is.EqualTo(new Vector2Int(1, 0)));
        }

        [Test]
        public void AStarSolver_RepeatedQueriesPreserveEqualCostRoute()
        {
            var solver = new AStarSolver(MakeMap(3, 2, true));
            var first = solver.FindPath(0, 0, 2, 1);
            var expected = new List<Vector2Int>();
            foreach (var node in first)
                expected.Add(new Vector2Int(node.X, node.Y));

            solver.FindPath(2, 1, 0, 0);
            var repeated = solver.FindPath(0, 0, 2, 1);
            var actual = new List<Vector2Int>();
            foreach (var node in repeated)
                actual.Add(new Vector2Int(node.X, node.Y));

            CollectionAssert.AreEqual(expected, actual);
        }

        [Test]
        public void AStarSolver_ResetsNodeStateBetweenQueries()
        {
            MapData map = MakeMap(5, 5, true);
            AStarSolver solver = new AStarSolver(map);

            Assert.IsNotNull(solver.FindPath(0, 0, 4, 4));
            Assert.IsNotNull(solver.FindPath(4, 4, 0, 0));
            Assert.IsNotNull(solver.FindPath(0, 4, 4, 0));
        }

        [Test]
        public void AStarSolver_DoesNotStartFromBlockedCell()
        {
            MapData map = MakeMap(3, 3, true);
            map.WalkabilityGrid[0, 0] = false;
            AStarSolver solver = new AStarSolver(map);

            Assert.IsNull(solver.FindPath(0, 0, 2, 2));
        }

        [Test]
        public void AStarSolver_FindsNearestWalkableCell()
        {
            MapData map = MakeMap(3, 3, false);
            map.WalkabilityGrid[2, 1] = true;
            AStarSolver solver = new AStarSolver(map);

            Assert.IsTrue(solver.TryGetNearestWalkableCoords(new Vector2Int(1, 1), 2, out Vector2Int coords));
            Assert.AreEqual(new Vector2Int(2, 1), coords);
            Assert.AreEqual(new Vector3(2.5f, 0f, 1.5f), solver.GetNearestWalkableWorldPos(new Vector3(1.5f, 0f, 1.5f), 2));
        }

        [Test]
        public void AStarSolver_PrefersBoundaryClearEndpoint_WhenEdgeCellIsWalkable()
        {
            MapData map = MakeMap(5, 5, true);
            AStarSolver solver = new AStarSolver(map);

            Assert.IsFalse(solver.IsWalkableWithBoundaryClearance(new Vector2Int(4, 4)));
            Assert.IsTrue(solver.TryGetNearestWalkableCoordsWithBoundaryClearance(
                new Vector2Int(4, 4),
                3,
                out Vector2Int coords));
            Assert.AreEqual(new Vector2Int(3, 3), coords);
        }

        [Test]
        public void AStarSolver_FindsNearestNavigationClearCell_AwayFromObstacle()
        {
            MapData map = MakeMap(7, 7, true);
            map.WalkabilityGrid[3, 3] = false;
            AStarSolver solver = new AStarSolver(map);

            Vector2Int nearObstacle = new Vector2Int(3, 2);

            Assert.IsTrue(solver.IsWalkableWithBoundaryClearance(nearObstacle));
            Assert.IsFalse(solver.IsWalkableWithNavigationClearance(nearObstacle));
            Assert.IsTrue(solver.TryGetNearestWalkableCoordsWithNavigationClearance(
                nearObstacle,
                3,
                out Vector2Int repaired));
            Assert.IsTrue(solver.HasObstacleClearance(repaired));
        }

        [Test]
        public void AStarSolver_NavigationClearPath_AvoidsObstacleAdjacentCells()
        {
            MapData map = MakeMap(7, 7, true);
            map.WalkabilityGrid[3, 3] = false;
            AStarSolver solver = new AStarSolver(map);

            var path = solver.FindPathWithNavigationClearance(1, 3, 5, 3);

            Assert.IsNotNull(path);
            foreach (PathNode node in path)
            {
                Assert.IsTrue(solver.HasObstacleClearance(new Vector2Int(node.X, node.Y)));
            }
        }

        [Test]
        public void AIMapNavigationUtility_DetectsCoverBetweenPositions()
        {
            MapData map = MakeMap(5, 3, true);
            map.WalkabilityGrid[2, 1] = false;
            AStarSolver solver = new AStarSolver(map);

            Assert.IsTrue(AIMapNavigationUtility.HasCoverBetween(
                solver,
                map.GetWorldPos(1, 1),
                map.GetWorldPos(3, 1)));
        }

        [Test]
        public void AIMapNavigationUtility_ReportsClearMapLineWhenUnblocked()
        {
            MapData map = MakeMap(5, 3, true);
            AStarSolver solver = new AStarSolver(map);

            Assert.IsFalse(AIMapNavigationUtility.HasCoverBetween(
                solver,
                map.GetWorldPos(1, 1),
                map.GetWorldPos(3, 1)));
        }

        [Test]
        public void AIMapNavigationUtility_BudgetSafeDestination_PrefersBoundaryClearCell()
        {
            MapData map = MakeMap(5, 5, true);
            AStarSolver solver = new AStarSolver(map);

            Vector3 resolved = AIMapNavigationUtility.ResolveBudgetSafeDestination(
                solver,
                null,
                map.GetWorldPos(4, 4));

            Assert.AreEqual(map.GetWorldPos(3, 3), resolved);
        }

        [Test]
        public void AIMapNavigationUtility_BudgetSafeDestination_PrefersObstacleClearCell()
        {
            MapData map = MakeMap(7, 7, true);
            map.WalkabilityGrid[3, 3] = false;
            AStarSolver solver = new AStarSolver(map);

            Vector3 resolved = AIMapNavigationUtility.ResolveBudgetSafeDestination(
                solver,
                null,
                map.GetWorldPos(3, 2));

            Assert.IsTrue(solver.HasObstacleClearance(solver.GetGridCoords(resolved)));
        }

        [Test]
        public void AStarSolver_SearchRecoversAfterDisconnectedRoute()
        {
            var map = MakeMap(5, 3, true);
            for (int y = 0; y < 3; y++)
                map.WalkabilityGrid[2, y] = false;
            var solver = new AStarSolver(map);

            Assert.IsNull(solver.FindPath(0, 1, 4, 1));
            var path = solver.FindPath(0, 0, 1, 2);
            Assert.IsNotNull(path);
            Assert.That(path[path.Count - 1].X, Is.EqualTo(1));
            Assert.That(path[path.Count - 1].Y, Is.EqualTo(2));
        }

        [Test]
        public void AStarSolver_OpeningAndClosingBridgeUpdatesRoute()
        {
            var map = MakeMap(3, 1, true);
            var solver = new AStarSolver(map);
            var bridge = new Vector2Int(1, 0);

            Assert.IsNotNull(solver.FindPath(0, 0, 2, 0));
            Assert.IsTrue(solver.TrySetWalkable(bridge, false));
            Assert.IsNull(solver.FindPath(0, 0, 2, 0));
            Assert.IsFalse(map.WalkabilityGrid[1, 0]);
            Assert.IsTrue(solver.TrySetWalkable(bridge, true));
            Assert.That(solver.FindPath(0, 0, 2, 0).Count, Is.EqualTo(2));
        }

        [Test]
        public void AStarSolver_IdenticalEndpointsReturnEmptyPathAcrossQueries()
        {
            var solver = new AStarSolver(MakeMap(3, 2, true));
            Assert.IsEmpty(solver.FindPath(1, 1, 1, 1));
            Assert.IsNotNull(solver.FindPath(0, 0, 2, 1));
            Assert.IsEmpty(solver.FindPath(1, 1, 1, 1));
        }

        [Test]
        public void AStarSolver_ObstacleDetourKeepsShortestCostInBothDirections()
        {
            var map = MakeMap(5, 3, true);
            map.WalkabilityGrid[2, 1] = false;
            var solver = new AStarSolver(map);

            for (int query = 0; query < 4; query++)
            {
                int startX = query % 2 == 0 ? 0 : 4;
                int endX = 4 - startX;
                var path = solver.FindPath(startX, 1, endX, 1);
                Assert.IsNotNull(path);
                int cost = 0;
                var previous = new Vector2Int(startX, 1);
                foreach (var node in path)
                {
                    var current = new Vector2Int(node.X, node.Y);
                    Assert.IsTrue(solver.IsWalkable(current));
                    int dx = Mathf.Abs(current.x - previous.x);
                    int dy = Mathf.Abs(current.y - previous.y);
                    Assert.That(dx, Is.LessThanOrEqualTo(1));
                    Assert.That(dy, Is.LessThanOrEqualTo(1));
                    Assert.That(dx + dy, Is.GreaterThan(0));
                    cost += dx == 1 && dy == 1 ? 14 : 10;
                    previous = current;
                }

                Assert.That(previous, Is.EqualTo(new Vector2Int(endX, 1)));
                Assert.That(cost, Is.EqualTo(48));
            }
        }

        [Test]
        public void AStarSolver_LengthQueriesMatchPathsAcrossSearches()
        {
            var map = MakeMap(5, 3, true);
            map.WalkabilityGrid[2, 1] = false;
            var solver = new AStarSolver(map);
            var path = solver.FindPath(0, 1, 4, 1);

            Assert.IsTrue(solver.TryGetPathLength(0, 1, 4, 1, out int length));
            Assert.That(length, Is.EqualTo(path.Count));
            Assert.IsTrue(solver.TryGetPathLength(1, 0, 1, 0, out int emptyLength));
            Assert.That(emptyLength, Is.Zero);

            solver.TrySetWalkable(new Vector2Int(4, 1), false);
            Assert.IsFalse(solver.TryGetPathLength(0, 1, 4, 1, out int failedLength));
            Assert.That(failedLength, Is.Zero);
            Assert.IsNotNull(solver.FindPath(0, 0, 1, 2));
        }

        [Test]
        public void AStarSolver_SingleColumnTraversesAndHonorsBlockedCell()
        {
            var solver = new AStarSolver(MakeMap(1, 5, true));
            var path = solver.FindPath(0, 0, 0, 4);
            Assert.That(path.Count, Is.EqualTo(4));
            for (int i = 0; i < path.Count; i++)
            {
                Assert.That(path[i].X, Is.Zero);
                Assert.That(path[i].Y, Is.EqualTo(i + 1));
            }

            solver.TrySetWalkable(new Vector2Int(0, 2), false);
            Assert.IsNull(solver.FindPath(0, 0, 0, 4));
            solver.TrySetWalkable(new Vector2Int(0, 2), true);
            Assert.That(solver.FindPath(0, 4, 0, 0).Count, Is.EqualTo(4));
        }

        private static MapData MakeMap(int width, int height, bool walkable)
        {
            MapData map = new MapData(width, height, 1f, Vector3.zero);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    map.WalkabilityGrid[x, y] = walkable;
                    map.BushGrid[x, y] = false;
                }
            }

            return map;
        }
    }
}
