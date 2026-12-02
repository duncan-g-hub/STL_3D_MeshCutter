using g3;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace MeshCutter.App;

public static class Converter
{
    public static MeshGeometry3D MeshConverter(DMesh3 mesh)
    {
        var positions = new Point3DCollection();
        var normals = new Vector3DCollection();
        var triangleIndices = new Int32Collection();

        foreach (int i in mesh.TriangleIndices())
        {
            var normal = mesh.GetTriNormal(i);
            var triangle = mesh.GetTriangle(i);

            for (int k = 0; k < 3; k++)
            {
                var v = mesh.GetVertex(triangle[k]);
                triangleIndices.Add(positions.Count);
                positions.Add(new Point3D(v.x, v.y, v.z));
                normals.Add(new Vector3D(normal.x, normal.y, normal.z));
            }
        }

        return new MeshGeometry3D
        {
            Positions = positions,
            Normals = normals,
            TriangleIndices = triangleIndices
        };
    }
}