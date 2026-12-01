using MeshCutter.Core;

namespace MeshCutter.Tests;

public partial class PieceViewModelTests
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
    public void SlicerPlan_WhenPieceIsCreated_FollowsTheDefaultAxisAndPosition()
    {
        var (piece, _, _) = CreatePiece();
        AssertPlan(piece.SlicerPlan, 0, 0, 12.5, 60, 30);
        Assert.Equal(1, piece.SlicerPlan!.Normal.x);
    }

    [Fact]
    public void SlicerPlan_ForTheTopPiece_IsPlacedOnThePlate()
    {
        var (piece, _, _) = CreatePiece(pieceIndex: 1);
        AssertPlan(piece.SlicerPlan, 0, 0, 12.5, 60, 30);
    }

    [Fact]
    public void SlicerPlan_WhenAxisChanges_FollowsTheNewAxis()
    {
        var (piece, _, _) = CreatePiece();
        piece.SlicerAxis = Axis.Z;
        piece.SlicerPosition = 10;
        AssertPlan(piece.SlicerPlan, 0, 0, 10, 60, 60);
        Assert.Equal(1, piece.SlicerPlan!.Normal.z);
    }

    [Fact]
    public void SlicerPlan_WhenPositionIsTooHighForThePiece_IsNull()
    {
        var (piece, _, _) = CreatePiece();
        piece.SlicerAxis = Axis.Z;
        piece.SlicerPosition = 24.7;
        Assert.Null(piece.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_WhenPositionIsJustInsideTheLimit_IsNotNull()
    {
        var (piece, _, _) = CreatePiece();
        piece.SlicerAxis = Axis.Z;
        piece.SlicerPosition = 24.3;
        Assert.NotNull(piece.SlicerPlan);
    }

    [Fact]
    public void SlicerPlan_WhenPositionChanges_RaisesPropertyChanged()
    {
        var (piece, _, _) = CreatePiece();
        Assert.PropertyChanged(piece, nameof(piece.SlicerPlan), () => piece.SlicerPosition = 10);
    }

    [Fact]
    public void SlicerPlan_OnAxisX_FollowsThePosition()
    {
        var (piece, _, _) = CreatePiece();
        piece.SlicerPosition = 7;
        AssertPlan(piece.SlicerPlan, 7, 0, 12.5, 60, 30);
    }
}