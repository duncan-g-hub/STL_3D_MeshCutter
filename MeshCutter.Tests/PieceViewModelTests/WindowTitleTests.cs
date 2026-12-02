using MeshCutter.App.ViewModels;
using MeshCutter.Core;

namespace MeshCutter.Tests;

public partial class PieceViewModelTests
{
    [Fact]
    public void WindowTitle_ForTheBottomPiece_ShowsItsIdAndItsParent()
    {
        var (piece, _, _) = CreatePiece(pieceIndex: 0);

        Assert.Equal("MeshCutter - cube 50mm - P2 : Bottom Slice of P1", piece.WindowTitle);
    }

    [Fact]
    public void WindowTitle_ForTheTopPiece_ShowsItsIdAndItsParent()
    {
        var (piece, _, _) = CreatePiece(pieceIndex: 1);

        Assert.Equal("MeshCutter - cube 50mm - P3 : Top Slice of P1", piece.WindowTitle);
    }

    [Fact]
    public void WindowTitle_AfterCuttingThePieceAgain_StaysTheSame()
    {
        var (piece, _, _) = CreatePiece(pieceIndex: 0);

        piece.SlicerAxis = Axis.Z;
        piece.SlicerPosition = 10;
        piece.CutMesh();

        Assert.Equal("MeshCutter - cube 50mm - P2 : Bottom Slice of P1", piece.WindowTitle);
    }

    [Fact]
    public void WindowTitle_ForTheChildrenOfP2_ShowP2AsTheirParent()
    {
        var (piece, fake, dialog) = CreatePiece(pieceIndex: 0);
        piece.SlicerAxis = Axis.Z;
        piece.SlicerPosition = 10;
        piece.CutMesh();

        var bottomCall = fake.Calls[0];
        var topCall = fake.Calls[1];
        var bottom = new PieceViewModel(bottomCall.Mesh, 80, 200, 150, 40, 60, 20, dialog, fake, bottomCall.CurrentPieceHistory, bottomCall.SharedHistory);
        var top = new PieceViewModel(topCall.Mesh, 80, 200, 150, 40, 60, 20, dialog, fake, topCall.CurrentPieceHistory, topCall.SharedHistory);

        Assert.Equal("MeshCutter - cube 50mm - P4 : Bottom Slice of P2", bottom.WindowTitle);
        Assert.Equal("MeshCutter - cube 50mm - P5 : Top Slice of P2", top.WindowTitle);
    }
}