using g3;
using MeshCutter.Core;

namespace MeshCutter.Tests;

public class SlicingPlanTests
{
    private const double Tolerance = 1e-3;

    private static DMesh3 LoadL()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "samples", "L 65x120x40.STL");
        var (_, mesh) = MeshLoader.GetMeshFromSTLFile(path);
        Assert.NotNull(mesh);
        Assert.True(mesh.IsClosed());
        MoveMesh.CenterMesh(mesh);

        var bounds = mesh.GetBounds();
        Assert.Equal(65, bounds.Width, Tolerance);
        Assert.Equal(120, bounds.Height, Tolerance);
        Assert.Equal(40, bounds.Depth, Tolerance);
        Assert.Equal(0, bounds.Center.x, Tolerance);
        Assert.Equal(0, bounds.Center.y, Tolerance);
        Assert.Equal(0, bounds.Min.z, Tolerance);
        return mesh;
    }

    private static void AssertVector(double x, double y, double z, Vector3d actual)
    {
        Assert.Equal(x, actual.x, Tolerance);
        Assert.Equal(y, actual.y, Tolerance);
        Assert.Equal(z, actual.z, Tolerance);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisX_ReturnsTheExpectedCenter()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.X, 5);

        AssertVector(5, 0, 20, plan.planCenter);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisX_ReturnsTheExpectedDirections()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.X, 5);

        AssertVector(1, 0, 0, plan.normal);
        AssertVector(0, 1, 0, plan.lengthDirection);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisX_ReturnsTheExpectedSize()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.X, 5);

        Assert.Equal(144, plan.length, Tolerance);   
        Assert.Equal(48, plan.width, Tolerance);     
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisY_ReturnsTheExpectedCenter()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Y, -10);

        AssertVector(0, -10, 20, plan.planCenter);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisY_ReturnsTheExpectedDirections()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Y, -10);

        AssertVector(0, 1, 0, plan.normal);
        AssertVector(0, 0, 1, plan.lengthDirection);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisY_ReturnsTheExpectedSize()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Y, -10);

        Assert.Equal(48, plan.length, Tolerance);    
        Assert.Equal(78, plan.width, Tolerance);   
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisZ_ReturnsTheExpectedCenter()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Z, 10);

        AssertVector(0, 0, 10, plan.planCenter);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisZ_ReturnsTheExpectedDirections()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Z, 10);

        AssertVector(0, 0, 1, plan.normal);
        AssertVector(1, 0, 0, plan.lengthDirection);
    }

    [Fact]
    public void CreateSlicingPlan_OnAxisZ_ReturnsTheExpectedSize()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Z, 10);

        Assert.Equal(78, plan.length, Tolerance);    // dimension en X : 65 x 1.2
        Assert.Equal(144, plan.width, Tolerance);    // dimension en Y : 120 x 1.2
    }

    [Fact]
    public void CreateSlicingPlan_WithoutMargin_HasTheSizeOfThePiece()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Z, 10, 0);

        Assert.Equal(65, plan.length, Tolerance);
        Assert.Equal(120, plan.width, Tolerance);
    }

    [Fact]
    public void CreateSlicingPlan_WithAMarginOfHalf_AddsHalfOnEachSide()
    {
        var plan = SlicingPlan.CreateSlicingPlan(LoadL(), Axis.Z, 10, 0.5);

        Assert.Equal(130, plan.length, Tolerance);   // 65 x (1 + 2 x 0.5)
        Assert.Equal(240, plan.width, Tolerance);    // 120 x (1 + 2 x 0.5)
    }
}