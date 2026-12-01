using g3;

namespace MeshCutter.Core;

public class SlicingPlan
{
    public Vector3d Center { get; }
    public Vector3d Normal { get; }
    public Vector3d LengthDirection { get; }
    public double Length { get; }
    public double Width { get; }

    public SlicingPlan(DMesh3 mesh, Axis slicerAxis, double slicerPosition, double margin = 0.1)
    {
        var bounds = mesh.GetBounds();
        double factor = 1 + 2 * margin;

        switch (slicerAxis)
        {
            case Axis.X:
                Center = new Vector3d(slicerPosition, bounds.Center.y, bounds.Center.z);
                Normal = new Vector3d(1, 0, 0);
                LengthDirection = new Vector3d(0, 1, 0);
                Length = bounds.Height * factor;
                Width = bounds.Depth * factor;
                break;
            case Axis.Y:
                Center = new Vector3d(bounds.Center.x, slicerPosition, bounds.Center.z);
                Normal = new Vector3d(0, 1, 0);
                LengthDirection = new Vector3d(0, 0, 1);
                Length = bounds.Depth * factor;
                Width = bounds.Width * factor;
                break;
            case Axis.Z:
                Center = new Vector3d(bounds.Center.x, bounds.Center.y, slicerPosition);
                Normal = new Vector3d(0, 0, 1);
                LengthDirection = new Vector3d(1, 0, 0);
                Length = bounds.Width * factor;
                Width = bounds.Height * factor;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(slicerAxis));
        }
    }
}