
namespace MeshCutter.Tests;

public partial class FileViewModelTests
{
    [Fact]
    public void WindowTitle_WhenNoFileLoaded_IsMeshCutter()
    {
        var viewModel = CreateViewModelWithoutFile();

        Assert.Equal("MeshCutter", viewModel.WindowTitle);
    }

    [Fact]
    public void WindowTitle_AfterLoadingFile_ShowsTheRootPieceId()
    {
        var (viewModel, _) = OpenL();

        Assert.Equal("MeshCutter - L 65x120x40 - P1", viewModel.WindowTitle);
    }

    [Fact]
    public void WindowTitle_WhenFileIsLoaded_RaisesPropertyChanged()
    {
        var viewModel = CreateViewModelWithoutFile();
        string cube = Path.Combine(AppContext.BaseDirectory, "samples", "cube 50mm.STL");

        Assert.PropertyChanged(viewModel, nameof(viewModel.WindowTitle), () => viewModel.LoadFile(cube));
    }

    [Fact]
    public void WindowTitle_AfterACut_StaysTheRootTitle()
    {
        var (viewModel, _) = OpenL();

        viewModel.CutMesh();

        Assert.Equal("MeshCutter - L 65x120x40 - P1", viewModel.WindowTitle);
    }
}