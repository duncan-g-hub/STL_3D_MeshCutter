using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Media.Media3D;
using g3;
using CommunityToolkit.Mvvm.Input;
using MeshCutter.App.ViewModels.Interfaces;
using MeshCutter.Core;

namespace MeshCutter.App.ViewModels;

public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    private string? _informations = "Informations : ";
    [ObservableProperty]
    private MeshGeometry3D? _mesh;
    private MeshInfo? _meshInfo; 

    [ObservableProperty]
    private double _printSizeX = 200;
    [ObservableProperty]
    private double _printSizeY = 200;
    [ObservableProperty]
    private double _printSizeZ = 200;
    [ObservableProperty]
    private double _marginX = 40;
    [ObservableProperty]
    private double _marginY = 60;
    [ObservableProperty]
    private double _marginZ = 20;
    [ObservableProperty]
    private int _piecesX;
    [ObservableProperty]
    private int _piecesY;
    [ObservableProperty]
    private int _piecesZ;
    [ObservableProperty]
    private string? _printErrorMessage;


    [ObservableProperty]
    private Axis _slicerAxis = Axis.X;
    [ObservableProperty]
    private double _slicerPosition = 0;
    [ObservableProperty]
    private DMesh3? _currentMesh;
    [ObservableProperty]
    private DMesh3? _meshBottom;
    [ObservableProperty]
    private DMesh3? _meshTop;
    [ObservableProperty]
    private string? _slicerErrorMessage;
    
    private readonly IPieceWindowService _pieceWindowService;

    [ObservableProperty]
    private History? _sharedHistory;
    [ObservableProperty]
    private PieceHistory? _currentPieceHistory;

    [ObservableProperty]
    private AxisAlignedBox3d _printVolumeBox;
    [ObservableProperty]
    private AxisAlignedBox3d _utilBox;

    [ObservableProperty]
    private Axis _rotationAxis = Axis.X;
    [ObservableProperty]
    private double _rotationAngle = 0.0;
    [ObservableProperty]
    private string? _rotateErrorMessage;

    [ObservableProperty]
    private SlicingPlan? _slicerPlan;

    [ObservableProperty]
    private string _windowTitle = "MeshCutter";


    protected BaseViewModel(IPieceWindowService pieceWindowService)
    {
        _pieceWindowService = pieceWindowService;
        GetBoxes();
        GetSlicingPlan();
    }

    partial void OnCurrentPieceHistoryChanged(PieceHistory? value)
    {
        UpdateWindowTitle();
    }
    
    private void UpdateWindowTitle()
    {
        var piece = CurrentPieceHistory;

        if (piece == null)
            WindowTitle = "MeshCutter";
        else if (piece.ParentId == null)
            WindowTitle = $"MeshCutter - {piece.FileName} - {piece.Id}";
        else
            WindowTitle = $"MeshCutter - {piece.FileName} - {piece.Id} : {piece.Side} Slice of {piece.ParentId}";
    }

    private void GetSlicingPlan()
    {
        if (CurrentMesh == null)
        {
            SlicerPlan = null;
            return;
        }
        var (origin, normal) = GetOriginAndNormal();
        var error = SlicerValidator.Validate(origin, normal, CurrentMesh.GetBounds(), Settings.MinThickness, CurrentMesh.IsClosed());
        if (error != null)
        {
            SlicerPlan = null;
        }
        else
        {
            SlicerPlan = new SlicingPlan(CurrentMesh, SlicerAxis, SlicerPosition, Settings.MarginPlan);
        }
    }

    partial void OnSlicerAxisChanged(Axis value) => GetSlicingPlan();
    partial void OnSlicerPositionChanged(double value) => GetSlicingPlan();
    partial void OnCurrentMeshChanged(DMesh3? value) => GetSlicingPlan();

    private void GetBoxes()
    {
        var errors = SpaceValidator.Validate(PrintSizeX, PrintSizeY, PrintSizeZ, MarginX, MarginY, MarginZ);
        if (errors.Count > 0)
        {
            PrintErrorMessage = SpaceErrorFormatter.Format(errors);
        }
        else
        {
            var margins = new Margins(MarginX, MarginY, MarginZ);
            var printVolume = new PrintVolume(PrintSizeX, PrintSizeY, PrintSizeZ);
            var (printVolumeBox, utilBox) = UtilVolumeBox.CreatePrintVolumeAndUtilBoxes(printVolume, margins);
            PrintVolumeBox = printVolumeBox;
            UtilBox = utilBox;
            PrintErrorMessage = null;
        }
    }

    protected void LoadMesh(DMesh3 mesh)
    {
        CurrentMesh = mesh;
        _meshInfo = MeshInfo.GetMeshInfo(mesh);
        Informations = GetModelInfos();
        Mesh = Converter.MeshConverter(mesh);
        Recalculate();
    }

    public List<AxisChoice> Choices { get; } = new()
    {
        new(AxisFormatter.FormatAxis(Axis.X), Axis.X),
        new(AxisFormatter.FormatAxis(Axis.Y), Axis.Y),
        new(AxisFormatter.FormatAxis(Axis.Z), Axis.Z),
    };

    [RelayCommand]
    public void CutMesh()
    {
        if (CurrentMesh != null)
        {
            var (origin, normal) = GetOriginAndNormal();
            var error = SlicerValidator.Validate(origin, normal, CurrentMesh.GetBounds(), Settings.MinThickness, CurrentMesh.IsClosed());
            if (error != null)
            {
                SlicerErrorMessage = SlicerErrorFormatter.Format(error);
            }
            else
            {
                try
                {
                    (MeshBottom, MeshTop, CurrentMesh) = MeshSlicer.Cut(CurrentMesh, origin, normal);
                }
                catch (InvalidOperationException ex)
                {
                    SlicerErrorMessage = $"Découpe impossible : {ex.Message}";
                    return;
                }
                MoveMesh.CenterMesh(MeshBottom);
                MoveMesh.CenterMesh(MeshTop);
                SlicerErrorMessage = null;
                if(SharedHistory != null && CurrentPieceHistory != null)
                {
                    var (historyBottom, historyTop) = SharedHistory.AddSlice(CurrentPieceHistory, SlicerAxis, SlicerPosition, MeshBottom, MeshTop);
                    _pieceWindowService.OpenSlicedPiece(MeshBottom, PrintSizeX, PrintSizeY, PrintSizeZ, MarginX, MarginY, MarginZ, historyBottom, SharedHistory);
                    _pieceWindowService.OpenSlicedPiece(MeshTop, PrintSizeX, PrintSizeY, PrintSizeZ, MarginX, MarginY, MarginZ, historyTop, SharedHistory);
                }
            }
        }
    }

    [RelayCommand]
    public void RotateMesh()
    {
        if (CurrentMesh != null)
        {
            double angle = ((RotationAngle % 360.0) + 360.0) % 360.0;
            if (angle != 0)
            {
                var error = AngleValidator.Validate(angle, CurrentMesh.IsClosed());
                if (error != null)
                {
                    RotateErrorMessage = AngleErrorFormatter.Format(error);
                }
                else
                {
                    RotateErrorMessage = null;
                    var rotatedMesh = MoveMesh.CopyAndRotateMesh(CurrentMesh, RotationAxis, angle);
                    MoveMesh.CenterMesh(rotatedMesh);
                    LoadMesh(rotatedMesh);
                    if(SharedHistory != null && CurrentPieceHistory != null)
                    {
                        var history = SharedHistory.AddRotation(CurrentPieceHistory, RotationAxis, angle, rotatedMesh);
                        CurrentPieceHistory = history;
                    }
                }
            }
            else 
            {
                RotateErrorMessage = null;
            }
        }
    }
    

    private (Vector3d, Vector3d) GetOriginAndNormal()
    {
        Vector3d origin = new Vector3d (0, 0, 0);
        Vector3d normal = new Vector3d (0, 0, 0);
        if (SlicerAxis == Axis.X)
        {
            origin.x = SlicerPosition;
            normal.x = 1;
        }
        else if (SlicerAxis == Axis.Y)
        {
            origin.y = SlicerPosition;
            normal.y = 1;
        }
        else if (SlicerAxis == Axis.Z)
        {
            origin.z = SlicerPosition;
            normal.z = 1;
        }
        return (origin, normal);
    }

    partial void OnPrintSizeXChanged(double value) => UpdatePrinterSpace();   
    partial void OnPrintSizeYChanged(double value) => UpdatePrinterSpace();
    partial void OnPrintSizeZChanged(double value) => UpdatePrinterSpace();
    partial void OnMarginXChanged(double value) => UpdatePrinterSpace();
    partial void OnMarginYChanged(double value) => UpdatePrinterSpace();
    partial void OnMarginZChanged(double value) => UpdatePrinterSpace();


    private void UpdatePrinterSpace()
    {
        Recalculate(); 
        GetBoxes();
    }

    private void Recalculate()
    {
        if (_meshInfo != null)
        {
            var errors = SpaceValidator.Validate(PrintSizeX, PrintSizeY, PrintSizeZ, MarginX, MarginY, MarginZ);
            if (errors.Count > 0)
            {
                PrintErrorMessage = SpaceErrorFormatter.Format(errors);
                PiecesX = 0;
                PiecesY = 0;
                PiecesZ = 0;
            }
            else
            {
                var margins = new Margins(MarginX, MarginY, MarginZ);
                var printVolume = new PrintVolume(PrintSizeX, PrintSizeY, PrintSizeZ);
                var cutPlanner = new CutPlanner(_meshInfo, printVolume, margins);
                PiecesX = cutPlanner.PiecesX;
                PiecesY = cutPlanner.PiecesY;
                PiecesZ = cutPlanner.PiecesZ;
                PrintErrorMessage = null;
            }
        }
    }

    private string GetModelInfos()
    {
        var m = _meshInfo;
        if (m != null)
        {
            string modelInfos = @$"Informations : 

Nombre de sommets : {m.VertexCount}
Nombre de triangles : {m.TriangleCount}

Axe X : {RoundedValue(m.SizeX)}mm
    De {RoundedValue(m.MinX)}mm à {RoundedValue(m.MaxX)}mm
Axe Y : {RoundedValue(m.SizeY)}mm
    De {RoundedValue(m.MinY)}mm à {RoundedValue(m.MaxY)}mm
Axe Z : {RoundedValue(m.SizeZ)}mm
    De {RoundedValue(m.MinZ)}mm à {RoundedValue(m.MaxZ)}mm

Superficie : {RoundedValue(m.Area)}mm²
Volume : {DisplayVolume(m)}
";
            return modelInfos;
        }
        return "Informations : ";
    }

    private string DisplayVolume(MeshInfo meshInfo)
    {
        if (meshInfo.IsClosed && meshInfo.Volume != null)
        {
            return $"{RoundedValue(meshInfo.Volume.Value)}mm³";
        }
        else
        {
            return "Volume non disponible, le modèle est ouvert.";
        }
    }

    private double RoundedValue(double value)
    {
        return Math.Round(value, 2);
    }
}
