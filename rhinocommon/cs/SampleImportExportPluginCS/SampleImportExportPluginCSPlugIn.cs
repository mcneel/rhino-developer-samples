using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Rhino;
using Rhino.DocObjects;
using Rhino.FileIO;
using Rhino.Geometry;
using Rhino.PlugIns;

namespace SampleImportExportPluginCS
{
  /// <summary>
  /// The C# counterpart of cpp/SampleImportExportPlugin: one plug-in that both reads and
  /// writes a format, derived from ImportExportPlugIn rather than from FileImportPlugIn
  /// and FileExportPlugIn.
  /// </summary>
  public class SampleImportExportPluginCSPlugIn : ImportExportPlugIn
  {
    public SampleImportExportPluginCSPlugIn()
    {
      Instance = this;
    }

    public static SampleImportExportPluginCSPlugIn Instance { get; private set; }

    private const string FileHeader = "# Rhino SampleImportExportPluginCS point file";
    private const string FileDescription = "Sample Point Files, C# (*.sampleptscs)";
    private const string FileExtension = ".sampleptscs";

    #region File types

    protected override FileTypeList AddFileTypes(FileReadOptions options)
    {
      // The last argument adds an Options button to the file dialog, which is what makes
      // DisplayImportOptionsDialog reachable.
      return new FileTypeList(FileDescription, FileExtension, true);
    }

    protected override FileTypeList AddFileTypes(FileWriteOptions options)
    {
      // Deliberately the same description and extension as the read list. A format the
      // plug-in both reads and writes normally looks identical in both dialogs, which is
      // why the options dialog is one override per direction.
      return new FileTypeList(FileDescription, FileExtension, true);
    }

    #endregion

    #region Reading

    protected override bool ReadFile(string filename, int index, RhinoDoc doc, FileReadOptions options)
    {
      if (string.IsNullOrEmpty(filename) || doc == null)
        return false;

      int pointCount = 0;
      try
      {
        foreach (string line in File.ReadLines(filename))
        {
          if (TryParsePoint(line, out Point3d point))
          {
            doc.Objects.AddPoint(point);
            pointCount++;
          }
        }
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
      {
        RhinoApp.WriteLine("SampleImportExportPluginCS could not read {0}: {1}", filename, ex.Message);
        return false;
      }

      if (pointCount > 0)
        doc.Views.Redraw();

      RhinoApp.WriteLine("Read {0} points from {1}", pointCount, filename);
      return true;
    }

    private static bool TryParsePoint(string line, out Point3d point)
    {
      point = Point3d.Unset;
      if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#", StringComparison.Ordinal))
        return false;

      string[] fields = line.Split(',');
      if (fields.Length != 3)
        return false;

      // InvariantCulture both ways: the file is portable, so it must not depend on the
      // decimal separator of the machine that wrote it.
      if (!double.TryParse(fields[0], NumberStyles.Float, CultureInfo.InvariantCulture, out double x) ||
          !double.TryParse(fields[1], NumberStyles.Float, CultureInfo.InvariantCulture, out double y) ||
          !double.TryParse(fields[2], NumberStyles.Float, CultureInfo.InvariantCulture, out double z))
        return false;

      point = new Point3d(x, y, z);
      return true;
    }

    #endregion

    #region Writing

    protected override WriteFileResult WriteFile(string filename, int index, RhinoDoc doc, FileWriteOptions options)
    {
      if (string.IsNullOrEmpty(filename) || doc == null)
        return WriteFileResult.Failure;

      // Export writes only what is selected; Save writes everything.
      var settings = new ObjectEnumeratorSettings
      {
        ObjectTypeFilter = ObjectType.Point,
        NormalObjects = true,
        LockedObjects = false,
        HiddenObjects = false,
        SelectedObjectsFilter = options.WriteSelectedObjectsOnly
      };

      var points = new List<Point3d>();
      foreach (RhinoObject obj in doc.Objects.GetObjectList(settings))
      {
        if (obj.Geometry is Point pointGeometry)
          points.Add(pointGeometry.Location);
      }

      try
      {
        using (var writer = new StreamWriter(filename, false))
        {
          writer.WriteLine(FileHeader);
          foreach (Point3d point in points)
          {
            writer.WriteLine("{0},{1},{2}",
              point.X.ToString("R", CultureInfo.InvariantCulture),
              point.Y.ToString("R", CultureInfo.InvariantCulture),
              point.Z.ToString("R", CultureInfo.InvariantCulture));
          }
        }
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
      {
        RhinoApp.WriteLine("SampleImportExportPluginCS could not write {0}: {1}", filename, ex.Message);
        return WriteFileResult.Failure;
      }

      RhinoApp.WriteLine("Wrote {0} points to {1}", points.Count, filename);
      return WriteFileResult.Success;
    }

    #endregion

    #region Options

    protected override void DisplayImportOptionsDialog(IntPtr parent, string description, string extension)
    {
      ShowOptionsMessage("import", description, extension);
    }

    protected override void DisplayExportOptionsDialog(IntPtr parent, string description, string extension)
    {
      ShowOptionsMessage("export", description, extension);
    }

    private static void ShowOptionsMessage(string direction, string description, string extension)
    {
      // Rhino.UI.Dialogs rather than a WinForms message box, so the plug-in stays
      // buildable and usable on Mac and Linux. The parent handle is unused for the
      // same reason.
      string message = string.Format(CultureInfo.CurrentCulture,
        "SampleImportExportPluginCS options for {0}.\r\n\r\nFile type: {1}\r\nExtension: {2}",
        direction, description, extension);

      Rhino.UI.Dialogs.ShowMessage(message, "SampleImportExportPluginCS");
    }

    #endregion
  }
}
