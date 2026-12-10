using AStarNickNS;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NSubstitute;
using System;

namespace AStarTests
{
    [TestClass]
    public class GridPlaceTests
    {
        // private static readonly GridPlaceGraph mockGridPlaceGraph = Substitute.For<GridPlaceGraph>(true);
        private static readonly GridPlace gridPlaceBase1 = new((-3, 5));
        private static readonly GridPlace gridPlaceDiag1 = new((-4, 6));
        private static readonly GridPlace gridPlaceStra1 = new((-3, 6));
        private static readonly GridPlace gridPlaceDistant1 = new((-60, 60));

        [TestMethod]
        public void TestDistanceFrom()
        {
            float expectedDistance = MathF.Sqrt(MathF.Pow((-60) - (-3), 2.0f) + MathF.Pow((60 - 5), 2.0f));
            float result =
                gridPlaceBase1.DistanceFrom(gridPlaceDistant1, NicUtils.Distances2D.HeuristicType.Euclidian);
            Assert.AreEqual(expectedDistance, result);
        }

        [TestMethod]
        public void TestDeltaFrom()
        {
            (int, int) expectedDelta = ((-60) - (-3), 60 - 5);
            Assert.AreEqual(expectedDelta, gridPlaceDistant1.DeltaFrom(gridPlaceBase1));
        }

        [TestMethod]
        public void TestIsDiagonalTo()
        {
            Assert.IsFalse(gridPlaceBase1.IsDiagonalTo(gridPlaceStra1));
            Assert.IsTrue(gridPlaceBase1.IsDiagonalTo(gridPlaceDiag1));
        }

        [TestMethod]
        public void TestIsAdjacentTo()
        {
            Assert.IsTrue(gridPlaceBase1.IsAdjacentTo(gridPlaceStra1));
            Assert.IsFalse(gridPlaceBase1.IsAdjacentTo(gridPlaceDiag1));
        }

        [TestMethod]
        public void TestToString()
        {
            Assert.AreEqual("(-3, 5)", gridPlaceBase1.ToString());
        }
    }
}