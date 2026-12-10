using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AStarNickNS;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AStarTests {
    [TestClass]
    public class PathfinderAttributesTests
    {
        ////////////// EQUALITY CONTRACT //////////////

        [TestMethod]
        public void TestEqualityIsReflexive()
        {
            Assert.IsTrue(new PathfinderAttributes(0.9f, "default").Equals(new PathfinderAttributes(0.9f, "default")));
            Assert.IsTrue(new PathfinderAttributes(1.5f, null).Equals(new PathfinderAttributes(1.5f, null)));
            Assert.IsTrue(default(PathfinderAttributes).Equals(default(PathfinderAttributes)));
        }

        [TestMethod]
        public void TestEqualityIsSymmetric()
        {
            PathfinderAttributes a = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes b = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes differentSize = new PathfinderAttributes(1.5f, "default");
            PathfinderAttributes differentLayer = new PathfinderAttributes(0.9f, "other");

            Assert.AreEqual(a.Equals(b), b.Equals(a));
            Assert.AreEqual(a.Equals(differentSize), differentSize.Equals(a));
            Assert.AreEqual(a.Equals(differentLayer), differentLayer.Equals(a));
            Assert.AreEqual(a.Equals(default(PathfinderAttributes)), default(PathfinderAttributes).Equals(a));
        }

        [TestMethod]
        public void TestEqualityIsTransitive()
        {
            PathfinderAttributes a = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes b = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes c = new PathfinderAttributes(0.9f, "default");

            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(b.Equals(c));
            Assert.IsTrue(a.Equals(c));
        }

        [TestMethod]
        public void TestObjectOverloadAgreesWithTypedOverload()
        {
            PathfinderAttributes a = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes equal = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes different = new PathfinderAttributes(1.5f, "default");

            Assert.AreEqual(a.Equals(equal), a.Equals((object)equal));
            Assert.AreEqual(a.Equals(different), a.Equals((object)different));
            Assert.AreEqual(((object)a).Equals(equal), ((object)a).Equals((object)equal));

            // The object overload must not blow up on null or unrelated types.
            Assert.IsFalse(a.Equals(null));
            Assert.IsFalse(a.Equals("default"));
            Assert.IsFalse(a.Equals(0.9f));
            Assert.IsFalse(a.Equals(new object()));
        }

        [TestMethod]
        public void TestEqualityConsidersSize()
        {
            Assert.IsFalse(new PathfinderAttributes(0.9f, "default").Equals(new PathfinderAttributes(1.5f, "default")));
            Assert.IsFalse(new PathfinderAttributes(0.0f, "default").Equals(new PathfinderAttributes(0.9f, "default")));
            Assert.IsTrue(new PathfinderAttributes(0.9f, "default").Equals(new PathfinderAttributes(0.9f, "default")));
        }

        [TestMethod]
        public void TestEqualityConsidersBlockageLayer()
        {
            Assert.IsFalse(new PathfinderAttributes(0.9f, "default").Equals(new PathfinderAttributes(0.9f, "other")));
            Assert.IsTrue(new PathfinderAttributes(0.9f, "default").Equals(new PathfinderAttributes(0.9f, "default")));

            // Hand-rolled string == comparison: null and "" are distinct blockage layers.
            // (DijkstraSolver normalises null/empty to "default", so this only matters for
            // callers that build cache keys directly.)
            Assert.IsFalse(new PathfinderAttributes(0.9f, null).Equals(new PathfinderAttributes(0.9f, "")));
            Assert.IsTrue(new PathfinderAttributes(0.9f, null).Equals(new PathfinderAttributes(0.9f, null)));
            Assert.IsTrue(new PathfinderAttributes(0.9f, "").Equals(new PathfinderAttributes(0.9f, "")));
        }

        //////////// HASH CONSISTENCY ////////////

        [TestMethod]
        public void TestEqualInstancesHaveEqualHashCodes()
        {
            PathfinderAttributes a = new PathfinderAttributes(0.9f, "default");
            PathfinderAttributes b = new PathfinderAttributes(0.9f, "default");
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());

            // Stable across repeated calls.
            Assert.AreEqual(a.GetHashCode(), a.GetHashCode());
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());

            // default() is consistent with an explicitly constructed equivalent.
            Assert.AreEqual(default(PathfinderAttributes).GetHashCode(),
                new PathfinderAttributes(0.0f, null).GetHashCode());
        }

        [TestMethod]
        public void TestDifferentInstancesGenerallyHaveDifferentHashCodes()
        {
            // Not a guarantee in general (hash collisions are always possible), but these
            // clearly distinct instances must not collide with each other.
            int defaultHash = default(PathfinderAttributes).GetHashCode();
            int sizedHash = new PathfinderAttributes(0.9f, "default").GetHashCode();
            int otherSizeHash = new PathfinderAttributes(1.5f, "default").GetHashCode();
            int otherLayerHash = new PathfinderAttributes(0.9f, "other").GetHashCode();
            int nullLayerHash = new PathfinderAttributes(0.9f, null).GetHashCode();

            Assert.AreNotEqual(defaultHash, sizedHash);
            Assert.AreNotEqual(sizedHash, otherSizeHash);
            Assert.AreNotEqual(sizedHash, otherLayerHash);
            Assert.AreNotEqual(sizedHash, nullLayerHash);
            Assert.AreNotEqual(otherSizeHash, otherLayerHash);
        }

            //////////// default() BEHAVIOUR RELIED ON BY SOLVERS ////////////

        [TestMethod]
        public void TestDefaultHasEmptyFields()
        {
            PathfinderAttributes attrs = default(PathfinderAttributes);
            Assert.AreEqual(0.0f, attrs.Size);
            Assert.IsNull(attrs.BlockageLayer);
        }

        [TestMethod]
        public void TestDefaultWorksAsDictionaryKey()
        {
            // CachingPathfinderObstacleIntersector uses PathfinderAttributes as a Dictionary key,
            // and solvers pass default() through to it, so default() must behave as a valid key.
            Dictionary<PathfinderAttributes, string> cache = new Dictionary<PathfinderAttributes, string>();
            cache[default(PathfinderAttributes)] = "default-entry";
            cache[new PathfinderAttributes(0.9f, "default")] = "normal-entry";

            Assert.AreEqual("default-entry", cache[default(PathfinderAttributes)]);
            Assert.AreEqual("default-entry", cache[new PathfinderAttributes(0.0f, null)]);
            Assert.AreEqual("normal-entry", cache[new PathfinderAttributes(0.9f, "default")]);
            Assert.AreEqual(2, cache.Count);

            // A null BlockageLayer and an empty-string BlockageLayer are distinct keys.
            cache[new PathfinderAttributes(0.9f, "")] = "empty-layer-entry";
            Assert.AreEqual(3, cache.Count);
            Assert.AreEqual("empty-layer-entry", cache[new PathfinderAttributes(0.9f, "")]);
        }

        [TestMethod]
        public void TestSolverNormalisesDefaultAttributes()
        {
            // DijkstraSolver.SolvePath defaults pathfinderAttributes to default() and normalises
            // an empty/null BlockageLayer to "default" and a non-positive Size to 0.9f. Solving with
            // default() must therefore give the same result as solving with the normalised attributes.
            GridPlaceGraph graph = new GridPlaceGraph(false, new HashSet<float> { 0.9f });
            graph.BuildFromFile("../../../Resources/excel_mazes/spiral_test.csv");
            SetupBlockagesFromTerrainCosts(graph);

            DijkstraSolver<GridPlace, (int, int)> solver = new DijkstraSolver<GridPlace, (int, int)>(graph);
            GridPlace startPlace = (GridPlace)graph.Places[(0, 0)];
            GridPlace targetPlace = (GridPlace)graph.Places[(9, 9)];

            List<GridPlace> pathWithDefault = solver.SolvePath(startPlace, targetPlace).ToList();
            List<GridPlace> pathWithNormalised = solver.SolvePath(startPlace, targetPlace, CancellationToken.None,
                new PathfinderAttributes(0.9f, "default")).ToList();

            Assert.AreEqual(58f, graph.GetPathCost(pathWithDefault.Select(place => place.Label).ToList()), 0.01f);
            Assert.AreEqual(58f, graph.GetPathCost(pathWithNormalised.Select(place => place.Label).ToList()), 0.01f);
            CollectionAssert.AreEqual(pathWithDefault.Select(place => place.Label).ToList(),
                pathWithNormalised.Select(place => place.Label).ToList());
        }

        private void SetupBlockagesFromTerrainCosts(GridPlaceGraph graph, string layerName = "default")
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
    }
}