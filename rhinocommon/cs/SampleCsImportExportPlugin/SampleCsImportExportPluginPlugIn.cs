using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Rhino;
using Rhino.Collections;
using Rhino.DocObjects;
using Rhino.FileIO;
using Rhino.Geometry;
using Rhino.PlugIns;

namespace SampleCsImportExportPlugin
{
  /// <summary>
  /// The C# counterpart of cpp/SampleImportExportPlugin: one plug-in that both reads and
  /// writes a format, derived from ImportExportPlugIn rather than from FileImportPlugIn
  /// and FileExportPlugIn. Its options are declared by SampleOptionsProvider.
  /// </summary>
  public class SampleCsImportExportPluginPlugIn : ImportExportPlugIn
  {
    public SampleCsImportExportPluginPlugIn()
    {
      Instance = this;
    }

    public static SampleCsImportExportPluginPlugIn Instance { get; private set; }

    private const string FileHeader = "# Rhino SampleCsImportExportPlugin point file";
    private const string FileDescription = "Sample Point Files, C# (*.sampleptscs)";
    private const string FileExtension = ".sampleptscs";

    #region File types

    protected override FileTypeList AddFileTypes(FileReadOptions options)
    {
      // The last argument adds an Options button to the file dialog. It opens the options
      // dialog Rhino builds from SampleOptionsProvider's declarations.
      return new FileTypeList(FileDescription, FileExtension, true);
    }

    protected override FileTypeList AddFileTypes(FileWriteOptions options)
    {
      // Deliberately the same description and extension as the read list. A format the
      // plug-in both reads and writes normally looks identical in both dialogs.
      return new FileTypeList(FileDescription, FileExtension, true);
    }

    #endregion

    #region Options

    // Rhino asks the provider for the options before every read and write of these file
    // types, and passes them to ReadFile and WriteFile in the OptionsDictionary. ReadFile and
    // WriteFile never prompt.
    protected override FileIOOptionsProvider CreateFileIOOptionsProvider()
    {
      return new SampleOptionsProvider();
    }

    #endregion

    #region Reading

    protected override bool ReadFile(string filename, int index, RhinoDoc doc, FileReadOptions options)
    {
      if (string.IsNullOrEmpty(filename) || doc == null)
        return false;

      ArchivableDictionary values = options.OptionsDictionary;
      double scale = SampleOptions.GetNumber(values, SampleOptions.Scale, SampleOptions.DefaultScale);
      bool groupPoints = SampleOptions.GetBool(values, SampleOptions.GroupPoints, SampleOptions.DefaultGroupPoints);

      var ids = new List<Guid>();
      try
      {
        foreach (string line in File.ReadLines(filename))
        {
          if (TryParsePoint(line, out Point3d point))
          {
            Guid id = doc.Objects.AddPoint(point * scale);
            if (id != Guid.Empty)
              ids.Add(id);
          }
        }
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
      {
        RhinoApp.WriteLine("SampleCsImportExportPlugin could not read {0}: {1}", filename, ex.Message);
        return false;
      }

      if (groupPoints && ids.Count > 0)
        doc.Groups.Add(ids);

      if (ids.Count > 0)
        doc.Views.Redraw();

      RhinoApp.WriteLine("Read {0} points from {1}", ids.Count, filename);
      return true;
    }

    // Any of the separators WriteFile writes: comma, space or tab.
    private static readonly char[] Separators = { ',', ' ', '\t' };

    private static bool TryParsePoint(string line, out Point3d point)
    {
      point = Point3d.Unset;
      if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith("#", StringComparison.Ordinal))
        return false;

      string[] fields = line.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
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

      ArchivableDictionary values = options.OptionsDictionary;
      string separator = SampleOptions.SeparatorText(
        SampleOptions.GetString(values, SampleOptions.Separator, SampleOptions.DefaultSeparator));
      // "R" writes the shortest text that reads back as the same double.
      string format = "R";
      if (!SampleOptions.GetBool(values, SampleOptions.FullPrecision, SampleOptions.DefaultFullPrecision))
      {
        int places = SampleOptions.GetInteger(values, SampleOptions.DecimalPlaces, SampleOptions.DefaultDecimalPlaces);
        // Rhino keeps the value in the declared range; a plug-in calling WriteFile directly may not.
        places = Math.Clamp(places, SampleOptions.MinimumDecimalPlaces, SampleOptions.MaximumDecimalPlaces);
        format = "F" + places.ToString(CultureInfo.InvariantCulture);
      }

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
            writer.WriteLine(string.Join(separator,
              point.X.ToString(format, CultureInfo.InvariantCulture),
              point.Y.ToString(format, CultureInfo.InvariantCulture),
              point.Z.ToString(format, CultureInfo.InvariantCulture)));
          }
        }
      }
      catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
      {
        RhinoApp.WriteLine("SampleCsImportExportPlugin could not write {0}: {1}", filename, ex.Message);
        return WriteFileResult.Failure;
      }

      RhinoApp.WriteLine("Wrote {0} points to {1}", points.Count, filename);
      return WriteFileResult.Success;
    }

    #endregion
  }

  /// <summary>
  /// Declares the options of both file types. From the declarations Rhino builds the options
  /// dialog, the command line prompt of -Import and -Export, and the settings it saves them in.
  /// </summary>
  internal sealed class SampleOptionsProvider : FileIOOptionsProvider
  {
    public override bool GetFileIOOptionDeclarations(FileIOOptionsContext context, FileIOOptionDeclarations declarations)
    {
      // Interactive reads and writes show the options dialog. This lets the dialog offer
      // "don't show this dialog again"; the Options button in the file dialog still opens it,
      // and the ResetMessageBoxes command clears it.
      declarations.OfferDontShowAgain = true;

      if (context.Direction == FileIODirection.Import)
      {
        declarations.AddNumber(SampleOptions.Scale, SampleOptions.DefaultScale, 1.0e-6, 1.0e6)
          .SetDescription("Multiplies every coordinate that is read");
        declarations.AddBool(SampleOptions.GroupPoints, "No", "Yes", SampleOptions.DefaultGroupPoints)
          .SetLabel("Put the points in a group");
        return true;
      }

      // Called again after every change, with the values so far in CurrentValues, so an
      // option can follow another one. Declare the same keys every time; SetAvailable(false)
      // on one that does not apply.
      bool fullPrecision = SampleOptions.DefaultFullPrecision;
      FileIOOptions current = context.CurrentValues;
      if (current != null && current.TryGetBool(SampleOptions.FullPrecision, out bool b))
        fullPrecision = b;

      declarations.AddList(SampleOptions.Separator, SampleOptions.DefaultSeparator)
        .AddChoice("Comma", SampleOptions.SeparatorComma)
        .AddChoice("Space", SampleOptions.SeparatorSpace)
        .AddChoice("Tab", SampleOptions.SeparatorTab);
      declarations.AddBool(SampleOptions.FullPrecision, "No", "Yes", SampleOptions.DefaultFullPrecision)
        .SetLabel("Full precision")
        .SetGroup("Numbers")
        .SetDescription("Write each coordinate with as many digits as it takes to read it back unchanged");
      declarations.AddInteger(SampleOptions.DecimalPlaces, SampleOptions.DefaultDecimalPlaces,
          SampleOptions.MinimumDecimalPlaces, SampleOptions.MaximumDecimalPlaces)
        .SetLabel("Decimal places")
        .SetGroup("Numbers")
        .SetAvailable(!fullPrecision);
      return true;
    }
  }

  /// <summary>
  /// Option keys and defaults, used by the declarations and by ReadFile and WriteFile.
  /// </summary>
  internal static class SampleOptions
  {
    // Import
    public const string Scale = "Scale";
    public const double DefaultScale = 1.0;
    public const string GroupPoints = "GroupPoints";
    public const bool DefaultGroupPoints = false;

    // Export
    public const string Separator = "Separator";
    public const string SeparatorComma = "comma";
    public const string SeparatorSpace = "space";
    public const string SeparatorTab = "tab";
    public const string DefaultSeparator = SeparatorComma;
    public const string FullPrecision = "FullPrecision";
    public const bool DefaultFullPrecision = true;
    public const string DecimalPlaces = "DecimalPlaces";
    public const int DefaultDecimalPlaces = 6;
    public const int MinimumDecimalPlaces = 0;
    public const int MaximumDecimalPlaces = 15;

    public static string SeparatorText(string separator)
    {
      switch (separator)
      {
        case SeparatorSpace: return " ";
        case SeparatorTab: return "\t";
        default: return ",";
      }
    }

    // Rhino puts every declared key in the dictionary. A plug-in that calls ReadFile or
    // WriteFile directly may leave keys out, so a missing key reads as its default.

    public static bool GetBool(ArchivableDictionary values, string key, bool defaultValue)
    {
      return values != null && values.TryGetBool(key, out bool value) ? value : defaultValue;
    }

    public static int GetInteger(ArchivableDictionary values, string key, int defaultValue)
    {
      return values != null && values.TryGetInteger(key, out int value) ? value : defaultValue;
    }

    public static double GetNumber(ArchivableDictionary values, string key, double defaultValue)
    {
      // Rhino passes a double. A direct caller may pass an Int32.
      if (values != null && values.TryGetValue(key, out object value))
      {
        if (value is double d)
          return d;
        if (value is int i)
          return i;
      }
      return defaultValue;
    }

    public static string GetString(ArchivableDictionary values, string key, string defaultValue)
    {
      return values != null && values.TryGetString(key, out string value) ? value : defaultValue;
    }
  }
}
