using g3;


namespace MeshCutter.Core;

public static class SlicingPlan
{
    public static (Vector3d planCenter, Vector3d normal, Vector3d lengthDirection, double length, double width) 
    CreateSlicingPlan(DMesh3 mesh, Axis slicerAxis, double slicerPosition, double margin)
    {
        var bounds = mesh.GetBounds();
        var planCenter = new Vector3d (0, 0, 0);
        var normal = new Vector3d (0, 0, 0);
        var lengthDirection = new Vector3d (0, 0, 0);
        double length = 0;
        double width = 0;

        if (slicerAxis == Axis.X)
        {
            planCenter.x = slicerPosition;
            planCenter.y = bounds.Center.y;
            planCenter.z = bounds.Center.z;
            normal.x = 1;
            lengthDirection.y = 1;
            length = bounds.Height * (1 + 2 * margin);
            width = bounds.Depth * (1 + 2 * margin);
        }
        else if (slicerAxis == Axis.Y)
        {
            planCenter.x = bounds.Center.x;
            planCenter.y = slicerPosition;
            planCenter.z = bounds.Center.z;
            normal.y = 1;
            lengthDirection.z = 1;
            length = bounds.Depth * (1 + 2 * margin);
            width = bounds.Width * (1 + 2 * margin);
        }
        else if (slicerAxis == Axis.Z)
        {
            planCenter.x = bounds.Center.x;
            planCenter.y = bounds.Center.y;
            planCenter.z = slicerPosition;
            normal.z = 1;
            lengthDirection.x = 1;
            length = bounds.Width * (1 + 2 * margin);
            width = bounds.Height * (1 + 2 * margin);
        }
        return (planCenter, normal, lengthDirection, length, width);
    }
}