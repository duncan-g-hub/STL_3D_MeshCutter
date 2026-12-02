using g3;
using MeshCutter.App;
using MeshCutter.Core;
using System.Windows.Media.Media3D;
 
namespace MeshCutter.Tests;
 
public class ConverterTests
{
    private static DMesh3 LoadCube()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "samples", "cube 50mm.STL");
        var (_, mesh) = MeshLoader.GetMeshFromSTLFile(path);
        Assert.NotNull(mesh);
        return mesh;
    }
 
    [Fact]
    public void MeshConverter_Cube_ProducesThreeVerticesPerTriangle()
    {
        var geometry = Converter.MeshConverter(LoadCube());
 
        Assert.Equal(36, geometry.Positions.Count);
        Assert.Equal(36, geometry.Normals.Count);
        Assert.Equal(36, geometry.TriangleIndices.Count);
    }
 
    [Fact]
    public void MeshConverter_Cube_EachTriangleHasItsOwnVertices()
    {
        var geometry = Converter.MeshConverter(LoadCube());
 
        for (int i = 0; i < geometry.TriangleIndices.Count; i++)
            Assert.Equal(i, geometry.TriangleIndices[i]);
    }
 
    [Fact]
    public void MeshConverter_Cube_EachOfTheSixDirectionsAppearsSixTimes()
    {
        var geometry = Converter.MeshConverter(LoadCube());
 
        var directions = new[]
        {
            new Vector3D( 1, 0, 0), new Vector3D(-1, 0, 0),
            new Vector3D( 0, 1, 0), new Vector3D( 0,-1, 0),
            new Vector3D( 0, 0, 1), new Vector3D( 0, 0,-1),
        };

        foreach (var direction in directions)
            Assert.Equal(6, geometry.Normals.Count(n => (n - direction).Length < 1e-6));
    }
 
    [Fact]
    public void MeshConverter_Cube_NormalIsPerpendicularToItsTriangle()
    {
        var geometry = Converter.MeshConverter(LoadCube());
 
        for (int t = 0; t < geometry.Positions.Count / 3; t++)
        {
            var p0 = geometry.Positions[3 * t];
            var p1 = geometry.Positions[3 * t + 1];
            var p2 = geometry.Positions[3 * t + 2];
            var normal = geometry.Normals[3 * t];
 
            Assert.Equal(0, Vector3D.DotProduct(normal, p1 - p0), 1e-6);
            Assert.Equal(0, Vector3D.DotProduct(normal, p2 - p0), 1e-6);
        }
    }
 
    [Fact]
    public void MeshConverter_Cube_NormalsPointOutward()
    {
        var mesh = LoadCube();
        var geometry = Converter.MeshConverter(mesh);
        var center = mesh.GetBounds().Center;
        var centerPoint = new Point3D(center.x, center.y, center.z);
 
        for (int t = 0; t < geometry.Positions.Count / 3; t++)
        {
            var p0 = geometry.Positions[3 * t];
            var p1 = geometry.Positions[3 * t + 1];
            var p2 = geometry.Positions[3 * t + 2];
            var centroid = new Point3D((p0.X + p1.X + p2.X) / 3, (p0.Y + p1.Y + p2.Y) / 3, (p0.Z + p1.Z + p2.Z) / 3);
            var normal = geometry.Normals[3 * t];

            Assert.Equal(25, Vector3D.DotProduct(normal, centroid - centerPoint), 1e-6);
        }
    }
 
    [Fact]
    public void MeshConverter_Cube_PositionsSpanFiftyMillimetersOnEachAxis()
    {
        var geometry = Converter.MeshConverter(LoadCube());
 
        Assert.Equal(50, geometry.Positions.Max(p => p.X) - geometry.Positions.Min(p => p.X), 1e-6);
        Assert.Equal(50, geometry.Positions.Max(p => p.Y) - geometry.Positions.Min(p => p.Y), 1e-6);
        Assert.Equal(50, geometry.Positions.Max(p => p.Z) - geometry.Positions.Min(p => p.Z), 1e-6);
    }
}