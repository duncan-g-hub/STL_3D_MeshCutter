using MeshCutter.Core;

namespace MeshCutter.Tests;

public partial class FileViewModelTests
{
    private static void AssertPlan(SlicingPlan? plan,
        double centerX, double centerY, double centerZ, double length, double width)
    {
        Assert.NotNull(plan);
        Assert.Equal(centerX, plan.Center.x, 1e-3);
        Assert.Equal(centerY, plan.Center.y, 1e-3);
        Assert.Equal(centerZ, plan.Center.z, 1e-3);
        Assert.Equal(length, plan.Length, 1e-3);
        Assert.Equal(width, plan.Width, 1e-3);
    }


    [Fact]
    public void SlicerPlan_WhenNoFileLoaded_IsNull()
    {
        var viewModel = CreateViewModelWithoutFile();
        Assert.Null(viewModel.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_AfterLoadingL_FollowsTheDefaultAxisAndPosition()
    {
        var (viewModel, _) = OpenL();
        AssertPlan(viewModel.SlicerPlan, 0, 0, 20, 144, 48);
        Assert.Equal(1, viewModel.SlicerPlan!.Normal.x);
    }

    [Fact]
    public void SlicerPlan_WhenAnotherFileIsLoaded_IsRecomputed()
    {
        var (viewModel, _) = OpenL();
        string cube = Path.Combine(AppContext.BaseDirectory, "samples", "cube 50mm.STL");
        viewModel.LoadFile(cube);
        AssertPlan(viewModel.SlicerPlan, 0, 0, 25, 60, 60);
    }

    [Fact]
    public void SlicerPlan_WhenAxisChanges_FollowsTheNewAxis()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerAxis = Axis.Z;
        viewModel.SlicerPosition = 10;
        AssertPlan(viewModel.SlicerPlan, 0, 0, 10, 78, 144);
        Assert.Equal(1, viewModel.SlicerPlan!.Normal.z);
    }

    [Fact]
    public void SlicerPlan_WhenPositionChanges_MovesTheCenterOnly()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerPosition = -10;
        AssertPlan(viewModel.SlicerPlan, -10, 0, 20, 144, 48);
    }

    [Fact]
    public void SlicerPlan_AfterRotation_FollowsTheRotatedPiece()
    {
        var (viewModel, _) = OpenL();
        viewModel.RotationAxis = Axis.Z;
        viewModel.RotationAngle = 90;
        viewModel.RotateMesh();
        AssertPlan(viewModel.SlicerPlan, 0, 0, 20, 78, 48); 
    }

    [Fact]
    public void SlicerPlan_WhenPositionChanges_RaisesPropertyChanged()
    {
        var (viewModel, _) = OpenL();
        Assert.PropertyChanged(viewModel, nameof(viewModel.SlicerPlan), () => viewModel.SlicerPosition = 10);
    }

    [Fact]
    public void SlicerPlan_WhenPositionIsTooHigh_IsNull()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerPosition = 32.1;
        Assert.Null(viewModel.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_WhenPositionIsTooLow_IsNull()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerPosition = -32.1;
        Assert.Null(viewModel.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_WhenPositionIsJustInsideTheLimits_IsNotNull()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerPosition = 31.9;
        Assert.NotNull(viewModel.SlicerPlan);
        viewModel.SlicerPosition = -31.9;
        Assert.NotNull(viewModel.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_WhenPositionIsNotANumber_IsNull()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerPosition = double.NaN;
        Assert.Null(viewModel.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_WhenPositionBecomesValidAgain_IsRestored()
    {
        var (viewModel, _) = OpenL();
        viewModel.SlicerPosition = 40;
        Assert.Null(viewModel.SlicerPlan);
        viewModel.SlicerPosition = 10;
        AssertPlan(viewModel.SlicerPlan, 10, 0, 20, 144, 48);
    }
}