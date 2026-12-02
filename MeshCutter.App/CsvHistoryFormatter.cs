
using MeshCutter.Core;
using System.Globalization;
using System.Text;

namespace MeshCutter.App;

public static class CsvHistoryFormatter
{
    public static string Format(IReadOnlyList<PieceHistory> pieces)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Piece ID;Parent ID;Name;SizeX;SizeY;SizeZ;Triangles;Volume");
        for (int i = 0; i < pieces.Count; i++)
        {
            var meshInfo = pieces[i].GetInfo();
            string sizeX = Math.Round(meshInfo.SizeX, 2).ToString(CultureInfo.InvariantCulture);
            string sizeY = Math.Round(meshInfo.SizeY, 2).ToString(CultureInfo.InvariantCulture);
            string sizeZ = Math.Round(meshInfo.SizeZ, 2).ToString(CultureInfo.InvariantCulture);
            string volume =  "";
            if (meshInfo.Volume != null)
            {
                volume = Math.Round(meshInfo.Volume.Value, 2).ToString(CultureInfo.InvariantCulture);
            }
            sb.AppendLine($"{pieces[i].Id};{pieces[i].ParentId};{Escape(pieces[i].Name)};{sizeX};{sizeY};{sizeZ};{meshInfo.TriangleCount};{volume}"); 
        }
        return sb.ToString(); 
    }

    private static string Escape(string field)
    {
        if (field.Contains(';') || field.Contains('"') || field.Contains('\n'))
            return "\"" + field.Replace("\"", "\"\"") + "\"";
        return field;
    }
}