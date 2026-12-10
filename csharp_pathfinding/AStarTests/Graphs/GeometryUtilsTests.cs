using AStarNickNS;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace AStarTests
{
    [TestClass]
    public class GeometryUtilsTests
    {
        [TestMethod]
        public void TestGetDistanceToLineSegment()
        {
            ////////////// PROJECTION OF POINT IS WITHIN THE LINE SEGMENT
            
            // Horizontal line
            Assert.AreEqual(10.0f, GeometryUtils.GetDistanceToLineSegment((0, 0), (1, 0), (0.5f, 10)), 1e-6f);
            Assert.AreEqual(10.0f, GeometryUtils.GetDistanceToLineSegment((0, 0), (1, 0), (0.5f, -10)), 1e-6f);

            // Vertical line
            Assert.AreEqual(10.0f, GeometryUtils.GetDistanceToLineSegment((0, 0), (0, 1), (10, 0.5f)), 1e-6f);
            Assert.AreEqual(10.0f, GeometryUtils.GetDistanceToLineSegment((0, 0), (0, 1), (-10, 0.5f)), 1e-6f);

            // 45 degree line
            // Point (0, 1) should be at distance 1/sqrt(2)
            Assert.AreEqual(1/MathF.Sqrt(2.0f), GeometryUtils.GetDistanceToLineSegment((0, 0), (1, 1), (0, 1)), 1e-6f);

            // Line points are same
            Assert.AreEqual(5.0f, GeometryUtils.GetDistanceToLineSegment((0, 0), (0, 0), (3, 4)), 1e-6f);
            
            ////////////// PROJECTION OF POINT IS BEYOND THE LINE SEGMENT
            Assert.AreEqual(MathF.Sqrt(2.0f), GeometryUtils.GetDistanceToLineSegment((0, 0), (1, 0), (2, 1)), 1e-6f);
            Assert.AreEqual(MathF.Sqrt(2.0f), GeometryUtils.GetDistanceToLineSegment((0, 0), (1, 0), (-1, 1)), 1e-6f);
        }

        [TestMethod]
        public void TestCircleFitsOnBoundary()
        {
            // Grid layout (3x3):
            // (0,2) (1,2) (2,2)
            // (0,1) (1,1) (2,1)
            // (0,0) (1,0) (2,0)
            bool[,] blockages = new bool[3, 3];

            // 1. Orthogonal fit (Horizontal)
            // Move (0,1) -> (1,1). Pathfinder size 0.9. No blockages.
            Assert.IsTrue(GeometryUtils.CircleFitsOnBoundary(0, 0, 1, 1, 1, 0.9f, blockages));

            // 2. Orthogonal blocked (Horizontal)
            // Move (0,1) -> (1,1). Pathfinder size 1.1. Block (0,0) or (1,0). 
            // Boundary midpoint is (0.5, 1). Checks vertices (0.5, 1 +/- 0.5) -> (0.5, 1.5) and (0.5, 0.5).
            // Vertex (0.5, 0.5) touches cells (0,0), (1,0), (0,1), (1,1).
            blockages[0, 0] = true;
            Assert.IsFalse(GeometryUtils.CircleFitsOnBoundary(0, 0, 1, 1, 1, 1.1f, blockages));
            blockages[0, 0] = false;

            // 3. Diagonal fit
            // Move (0,0) -> (1,1). Pathfinder size 0.9.
            Assert.IsTrue(GeometryUtils.CircleFitsOnBoundary(1, 0, 0, 1, 1, 0.9f, blockages));

            // 4. Diagonal blocked
            // Move (0,0) -> (1,1). Pathfinder size 1.5. 
            // Midpoint (0.5, 0.5). Direction (1,1). Perpendicular (1, -1).
            // Vertex check at (0.5, 0.5) + SQRT2 * (1, -1) etc.
            // Vertex (1, 0) or (0, 1) are reached if halfSize >= 0.5 * SQRT2 approx 0.707.
            // So pathfinderSize >= 1.414 should fail if (1,0) is blocked.
            blockages[1, 0] = true;
            Assert.IsFalse(GeometryUtils.CircleFitsOnBoundary(1, 0, 0, 1, 1, 1.5f, blockages));
            blockages[1, 0] = false;

            // 5. Boundary condition (Out of bounds should not block)
            // Move (0,0) -> (1,0). Size 2.0.
            // Midpoint (0.5, 0). Checks vertices (0.5, 0.5) and (0.5, -0.5).
            // (0.5, -0.5) touches cells (0,-1), (1,-1) which are out of bounds.
            Assert.IsTrue(GeometryUtils.CircleFitsOnBoundary(0, 0, 0, 1, 0, 2.0f, blockages));
        }

        [TestMethod]
        public void TestIsGridCellBlocked()
        {
            // Grid layout (3x3):
            // (0,2) (1,2) (2,2)
            // (0,1) (1,1) (2,1)
            // (0,0) (1,0) (2,0)
            bool[,] blockages = new bool[3, 3];
            blockages[1, 1] = true;

            ////////////// IN BOUNDS RETURNS THE UNDERLYING CELL STATE

            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, 0, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(2, 1, blockages));
            Assert.IsTrue(GeometryUtils.IsGridCellBlocked(1, 1, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(2, 2, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, 2, blockages));

            // An all-blocked grid is blocked everywhere in bounds.
            bool[,] allBlocked = new bool[3, 3];
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    allBlocked[x, y] = true;
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    Assert.IsTrue(GeometryUtils.IsGridCellBlocked(x, y, allBlocked));

            ////////////// OUT OF BOUNDS IS NEVER BLOCKED
            // (This is the contract CircleFitsOnBoundary relies on for boundary moves.)

            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(-1, 0, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, -1, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(3, 0, blockages)); // x == width
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, 3, blockages)); // y == height
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(-1, -1, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(100, 100, blockages));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(-100, -100, blockages));
            // Out of bounds stays unblocked even when every in-bounds cell is blocked.
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(3, 1, allBlocked));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(1, 3, allBlocked));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(-1, 1, allBlocked));

            // 1x1 grid: only (0, 0) is in bounds.
            bool[,] single = new bool[1, 1];
            single[0, 0] = true;
            Assert.IsTrue(GeometryUtils.IsGridCellBlocked(0, 0, single));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(1, 0, single));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, 1, single));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(-1, 0, single));

            ////////////// FIRST ARGUMENT INDEXES DIMENSION 0
            // A non-square grid (2 wide x 5 tall) pins down the (x, y) argument order.

            bool[,] tall = new bool[2, 5];
            tall[1, 3] = true;
            Assert.IsTrue(GeometryUtils.IsGridCellBlocked(1, 3, tall));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, 3, tall));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(0, 0, tall));
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(2, 1, tall)); // x == width
            Assert.IsFalse(GeometryUtils.IsGridCellBlocked(1, 5, tall)); // y == height
        }

        [TestMethod]
        public void TestIsGridVertexBlocked()
        {
            // Grid layout (3x3):
            // (0,2) (1,2) (2,2)
            // (0,1) (1,1) (2,1)
            // (0,0) (1,0) (2,0)
            bool[,] blockages = new bool[3, 3];

            // A vertex (vx, vy) is blocked when any cell it touches is blocked: the cells
            // (x1, y1), (x1, y2), (x2, y1), (x2, y2) where x1 = (int)(vx - 0.5f),
            // x2 = (int)(vx + 0.5f) (truncation towards zero), and likewise for y.
            // Out-of-bounds cells count as unblocked.

            ////////////// UNBLOCKED GRID: NOTHING IS EVER BLOCKED

            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(1.0f, 1.0f, blockages));
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(2.5f, 2.5f, blockages));
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(-0.5f, 0.5f, blockages));

            ////////////// VERTEX TOUCHES THE FOUR SURROUNDING CELLS

            // Vertex (0.5, 0.5) touches cells (0,0), (1,0), (0,1), (1,1).
            // Blocking any one of them blocks the vertex; blocking a distant cell does not.
            blockages[0, 0] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            blockages[0, 0] = false;
            blockages[1, 0] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            blockages[1, 0] = false;
            blockages[0, 1] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            blockages[0, 1] = false;
            blockages[1, 1] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            blockages[1, 1] = false;
            blockages[2, 2] = true; // Distant cell: not touched by vertex (0.5, 0.5).
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            blockages[2, 2] = false;

            // An integer-coordinate vertex (1.0, 1.0) also touches cells (0,0), (1,0),
            // (0,1), (1,1): (int)(1.0 - 0.5) == 0 and (int)(1.0 + 0.5) == 1.
            blockages[0, 0] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(1.0f, 1.0f, blockages));
            blockages[0, 0] = false;
            blockages[1, 1] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(1.0f, 1.0f, blockages));
            blockages[1, 1] = false;

            // A vertex shifted by one cell touches the next set of cells: vertex (1.5, 0.5)
            // touches cells (1,0), (2,0), (1,1), (2,1) — column 0 is not touched.
            blockages[2, 0] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(1.5f, 0.5f, blockages));
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(0.5f, 0.5f, blockages));
            blockages[2, 0] = false;
            blockages[0, 0] = true;
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(1.5f, 0.5f, blockages));
            blockages[0, 0] = false;

            ////////////// OUT OF BOUNDS

            // A vertex fully outside the grid touches only out-of-bounds cells, which never
            // count as blocked — even when every in-bounds cell is blocked.
            bool[,] allBlocked = new bool[3, 3];
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    allBlocked[x, y] = true;

            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(5.0f, 5.0f, allBlocked));
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(-5.0f, -5.0f, allBlocked));
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(100.0f, -100.0f, allBlocked));

            // A vertex partially outside the grid: (-0.5, 0.5) touches cells (-1,0), (-1,1)
            // [out of bounds] and (0,0), (0,1). Only the in-bounds ones can block it.
            blockages[0, 0] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(-0.5f, 0.5f, blockages));
            blockages[0, 0] = false;
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(-0.5f, 0.5f, blockages));

            // Vertex (2.5, 2.5) touches cells (2,2) [in bounds] and (3,2), (2,3), (3,3) [out].
            blockages[2, 2] = true;
            Assert.IsTrue(GeometryUtils.IsGridVertexBlocked(2.5f, 2.5f, blockages));
            blockages[2, 2] = false;
            Assert.IsFalse(GeometryUtils.IsGridVertexBlocked(2.5f, 2.5f, blockages));
        }
    }
}