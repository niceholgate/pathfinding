using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using AStarNickNS;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NicUtils;

namespace AStarTests {
    [TestClass]
    public class DijkstraSolverTests
    {

        // private static GenericPlaceGraph _genericPlaceGraph = new();
        // private readonly GenericPlace A = new("A", _genericPlaceGraph);
        // private readonly GenericPlace B = new("B", _genericPlaceGraph);
        // private readonly GenericPlace C = new("C", _genericPlaceGraph);
        // private readonly GenericPlace D = new("D", _genericPlaceGraph);
        // private readonly GenericPlace E = new("E", _genericPlaceGraph);
        // private readonly GenericPlace F = new("F", _genericPlaceGraph);
        // private readonly GenericPlace G = new("G", _genericPlaceGraph);

        // /*               E -3- F -3- G (END)
        //  *               |
        //  *               2
        //  *               |
        //  * A (START) -2- B -5- C -2- D 
        //  * 
        //  * A->B->E->F->G takes 10 (should pick this path)
        //  * A->B->C->D->G takes 11
        //  */
        // [TestInitialize]
        // public void TestFixtureSetup() {
        //     A.ExplicitNeighboursWithCosts.Add(B, 2.0);
        //     B.ExplicitNeighboursWithCosts.Add(A, 2.0);
        //     B.ExplicitNeighboursWithCosts.Add(C, 5.0);
        //     B.ExplicitNeighboursWithCosts.Add(E, 2.0);
        //     C.ExplicitNeighboursWithCosts.Add(B, 5.0);
        //     C.ExplicitNeighboursWithCosts.Add(D, 2.0);
        //     D.ExplicitNeighboursWithCosts.Add(C, 2.0);
        //     D.ExplicitNeighboursWithCosts.Add(G, 2.0);
        //     E.ExplicitNeighboursWithCosts.Add(B, 2.0);
        //     E.ExplicitNeighboursWithCosts.Add(F, 3.0);
        //     F.ExplicitNeighboursWithCosts.Add(E, 3.0);
        //     F.ExplicitNeighboursWithCosts.Add(G, 3.0);
        //     G.ExplicitNeighboursWithCosts.Add(D, 2.0);
        //     G.ExplicitNeighboursWithCosts.Add(F, 3.0);
        //     _sut = new(A, G);
        // }
        
        // [TestMethod]
        // public void TestFindsBestPath() {
        //    
        //     string[] expectedOptimalPathLabels = new string[5] { "A", "B", "E", "F", "G" };
        //
        //     _sut.Solve();
        //     IEnumerable<IPlace<string>> optimalPath = _sut.ReconstructPath();
        //     //IEnumerable<GenericPlace> optimalPath = _sut.ReconstructPath();
        //     List<String> optimalPathLabels = optimalPath.Select(place => place.Label).ToList();
        //     Assert.IsTrue(optimalPathLabels.SequenceEqual(expectedOptimalPathLabels));
        // }
        //
        // [TestMethod]
        // public void TestNullPathIfNoSolutionFound() {
        //     /*               E     F -3- G (END)
        //         *               |
        //         *               2
        //         *               |
        //         * A (START) -2- B -5- C     D 
        //         * 
        //         * There should be no path
        //         */
        //     C.ExplicitNeighboursWithCosts.Remove(D);
        //     D.ExplicitNeighboursWithCosts.Remove(C);
        //     E.ExplicitNeighboursWithCosts.Remove(F);
        //     F.ExplicitNeighboursWithCosts.Remove(E);
        //
        //     _sut.Solve();
        //     Assert.IsNull(_sut.ReconstructPath());
        // }

        
        private DijkstraSolver<GenericPlace, string> _sutGenericPlace;
        
        private DijkstraSolver<GridPlace, (int, int)> _sutGridPlace;
        
        [TestMethod]
        public void TestFindsShortestPathGenericPlaceGraph()
        {
            GenericPlaceGraph graph = new GenericPlaceGraph();
            graph.BuildFromFile("../../../Resources/mermaid_networks/net1.mmd");
            _sutGenericPlace = new DijkstraSolver<GenericPlace, string>(graph);
            var startPlace = (GenericPlace)graph.Places["A"];
            var targetPlace = (GenericPlace)graph.Places["G"];

            List<IPlace<string>> expected = new List<IPlace<string>>
            {
                graph.Places["A"],
                graph.Places["C"],
                graph.Places["B"],
                graph.Places["E"],
                graph.Places["F"],
                graph.Places["G"],
            };
            
            List<GenericPlace> actual = _sutGenericPlace.SolvePath(startPlace, targetPlace).ToList();
            
            CollectionAssert.AreEqual(expected, actual);
        }
        
        public static IEnumerable<object[]> PathfinderTestData()
        {
            // Test various mazes with/without diagonality, including with "swamps" (higher movement cost areas).
            // Small pathfinders only (they're smaller than the cell size i.e. they fit anywhere).
            yield return new object[] { "spiral_test.csv", (0, 0), (9, 9), 58f, true, 0.9f };
            yield return new object[] { "spiral_test.csv", (0, 0), (9, 9), 58f, false, 0.9f };
            yield return new object[] { "spiral_hole1_test.csv", (0, 0), (9, 9), 22f, true, 0.9f };
            yield return new object[] { "spiral_hole1_test.csv", (0, 0), (9, 9), 22f, false, 0.9f };
            yield return new object[] { "spiral_hole2_test.csv", (0, 0), (9, 9), 51.41f, true, 0.9f };
            yield return new object[] { "spiral_hole2_test.csv", (0, 0), (9, 9), 52f, false, 0.9f };
            yield return new object[] { "spiral_hole3_test.csv", (0, 0), (9, 9), 40f, true, 0.9f };
            yield return new object[] { "spiral_hole3_test.csv", (0, 0), (9, 9), 40f, false, 0.9f };
            yield return new object[] { "walls_test.csv", (7, 12), (26, 15), 39.41f, true, 0.9f };
            yield return new object[] { "walls_test.csv", (7, 12), (26, 15), 40f, false, 0.9f };
            yield return new object[] { "walls_and_swamps_test.csv", (4, 1), (6, 7), 14.83f, true, 0.9f };
            yield return new object[] { "walls_and_swamps_test.csv", (4, 1), (6, 7), 18f, false, 0.9f };
            
            // Test larger pathfinders.
            yield return new object[] { "walls_test.csv", (0, 1), (24, 15), 36.24f, true, 0.9f };
            yield return new object[] { "walls_test.csv", (0, 1), (24, 15), 95.05f, true, 1.9f };
        }

        protected void SetupBlockagesFromTerrainCosts(GridPlaceGraph graph, string layerName = "default")
        {
            int width = graph.GetWidth();
            int height = graph.GetHeight();
            bool[,] blockages = new bool[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    blockages[x, y] = graph.GetTerrainCost((x, y)) <= 0;
                }
            }
            graph.SetBlockageLayer(layerName, blockages);
        }

        [TestMethod]
        [DynamicData(nameof(PathfinderTestData))]
        public virtual void TestFindsShortestPathGridPlaceGraph(string mazeFile, (int, int) start, (int, int) target,
            float expectedPathCost, bool diagonalNeighbours, float pathfinderSize)
        {
            GridPlaceGraph graph = new(
                diagonalNeighbours,
                new HashSet<float>{pathfinderSize});
            graph.BuildFromFile($"../../../Resources/excel_mazes/{mazeFile}");
            SetupBlockagesFromTerrainCosts(graph);
            _sutGridPlace = new DijkstraSolver<GridPlace, (int, int)>(graph);
            var startPlace = (GridPlace)graph.Places[start];
            var targetPlace = (GridPlace)graph.Places[target];

            List<GridPlace> path = _sutGridPlace.SolvePath(startPlace, targetPlace, CancellationToken.None, new PathfinderAttributes(pathfinderSize, "default")).ToList();

            TestHelpers.AssertEqualWithinTolerance(
                expectedPathCost,
                graph.GetPathCost(path.Select(place => place.Label).ToList()),
                0.01f);
        }
        
        [TestMethod]
        public virtual void TestExceptionIfGraphDisjoint()
        {
            GenericPlaceGraph graph = new GenericPlaceGraph();
            GenericPlace A = new GenericPlace("A");
            GenericPlace B = new GenericPlace("B");
            graph.Places.Add("A", A);
            graph.Places.Add("B", B);
            _sutGenericPlace = new DijkstraSolver<GenericPlace, string>(graph);
            TestHelpers.AssertThrowsExceptionWithMessage<IOException>(
                () => _sutGenericPlace.SolvePath(A, B),
                "Cannot support a disjoint Graph!");
        }
        
        [TestMethod]
        public virtual void TestExceptionIfStartNotOnGraph()
        {
            GenericPlaceGraph graph = new GenericPlaceGraph();
            graph.BuildFromFile("../../../Resources/mermaid_networks/net1.mmd");
            GenericPlace notOnGraph = new GenericPlace("H");
            var targetPlace = (GenericPlace)graph.Places["G"];
            _sutGenericPlace = new DijkstraSolver<GenericPlace, string>(graph);
            TestHelpers.AssertThrowsExceptionWithMessage<IOException>(
                () => _sutGenericPlace.SolvePath(notOnGraph, targetPlace),
                "The start place (\"H\") is not on the graph!");
        }
        
        [TestMethod]
        public virtual void TestExceptionIfTargetNotOnGraph()
        {
            GenericPlaceGraph graph = new GenericPlaceGraph();
            graph.BuildFromFile("../../../Resources/mermaid_networks/net1.mmd");
            GenericPlace notOnGraph = new GenericPlace("H");
            var startPlace = (GenericPlace)graph.Places["A"];
            _sutGenericPlace = new DijkstraSolver<GenericPlace, string>(graph);
            TestHelpers.AssertThrowsExceptionWithMessage<IOException>(
                () => _sutGenericPlace.SolvePath(startPlace, notOnGraph),
                "The target place (\"H\") is not on the graph!");
        }

        ////////////// COOPERATIVE CANCELLATION (CancellationToken)

        [TestMethod]
        public virtual void TestThrowsOperationCanceledExceptionIfTokenPreCancelled()
        {
            // A token that is already cancelled when SolvePath is called must throw
            // OperationCanceledException from the ThrowIfCancellationRequested check at
            // the top of the solver's main loop — even though the graph is valid and a
            // path exists (i.e. it is the cancellation, not graph validation, that aborts).
            GenericPlaceGraph graph = new GenericPlaceGraph();
            graph.BuildFromFile("../../../Resources/mermaid_networks/net1.mmd");
            _sutGenericPlace = new DijkstraSolver<GenericPlace, string>(graph);
            var startPlace = (GenericPlace)graph.Places["A"];
            var targetPlace = (GenericPlace)graph.Places["G"];

            using CancellationTokenSource cts = new CancellationTokenSource();
            cts.Cancel();
            Assert.IsTrue(cts.IsCancellationRequested);
            Assert.ThrowsException<OperationCanceledException>(
                () => _sutGenericPlace.SolvePath(startPlace, targetPlace, cts.Token));
        }

        [TestMethod]
        public virtual void TestThrowsOperationCanceledExceptionIfTokenCancelledMidSolve()
        {
            // The token is NOT cancelled when SolvePath is called: the search itself
            // cancels it the first time it queries a place's CostToLeave, which happens
            // inside the solver's main loop. The next ThrowIfCancellationRequested check
            // (top of the following iteration) must throw OperationCanceledException —
            // i.e. the check is performed per iteration, not just once at the start.
            // No threads or timing are involved: the cancellation is deterministic
            // because the custom places cancel synchronously from CostToLeave.
            using CancellationTokenSource cts = new CancellationTokenSource();
            TokenCancellingPlaceGraph graph = new TokenCancellingPlaceGraph();
            TokenCancellingPlace a = new TokenCancellingPlace("A", cts.Cancel);
            TokenCancellingPlace b = new TokenCancellingPlace("B", cts.Cancel);
            a.Neighbours.Add(b);
            b.Neighbours.Add(a);
            graph.Places.Add("A", a);
            graph.Places.Add("B", b);

            Assert.IsFalse(cts.IsCancellationRequested);
            DijkstraSolver<TokenCancellingPlace, string> solver =
                new DijkstraSolver<TokenCancellingPlace, string>(graph);
            Assert.ThrowsException<OperationCanceledException>(
                () => solver.SolvePath(a, b, cts.Token));
            Assert.IsTrue(cts.IsCancellationRequested);
        }

        [TestMethod]
        public virtual void TestFindsPathIfTokenNeverCancelled()
        {
            // Control for the two cancellation tests: the same custom harness solves
            // normally with a token that is never cancelled, proving the harness itself
            // is sound and that cancellation is what aborts the search.
            TokenCancellingPlaceGraph graph = new TokenCancellingPlaceGraph();
            TokenCancellingPlace a = new TokenCancellingPlace("A", () => { });
            TokenCancellingPlace b = new TokenCancellingPlace("B", () => { });
            a.Neighbours.Add(b);
            b.Neighbours.Add(a);
            graph.Places.Add("A", a);
            graph.Places.Add("B", b);

            DijkstraSolver<TokenCancellingPlace, string> solver =
                new DijkstraSolver<TokenCancellingPlace, string>(graph);
            List<TokenCancellingPlace> path = solver.SolvePath(a, b, CancellationToken.None).ToList();
            CollectionAssert.AreEqual(new List<TokenCancellingPlace> { a, b }, path);
        }

        // A minimal place whose CostToLeave cancels an external token: used to cancel a
        // solve deterministically mid-search (the solver queries CostToLeave inside its
        // main loop, and CheckDisjoint never does).
        private sealed class TokenCancellingPlace : IPlace<string>
        {
            private readonly Action _onCostToLeave;

            public string Label { get; init; }
            public ISet<IPlace<string>> Neighbours { get; } = new HashSet<IPlace<string>>();

            public TokenCancellingPlace(string label, Action onCostToLeave)
            {
                Label = label;
                _onCostToLeave = onCostToLeave;
            }

            public float CostToLeave(IPlace<string> to, PlaceGraph<string> graph)
            {
                _onCostToLeave();
                return 1.0f;
            }
        }

        // The smallest possible PlaceGraph for the cancellation tests: every place in the
        // graph is accessible from every other, and leaving costs 1.0.
        private sealed class TokenCancellingPlaceGraph : PlaceGraph<string>
        {
            protected override bool PlaceAccessible(string from, string to, PathfinderAttributes attrs)
                => Places.ContainsKey(to);

            public override float CostToLeave(string from, string to) => 1.0f;
        }
    }
}
