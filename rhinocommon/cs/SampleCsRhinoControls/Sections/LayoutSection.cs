using System.Runtime.InteropServices;
using Eto.Forms;
using Rhino;
using Rhino.Resources;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// The layout helpers that give a panel Rhino's padding and spacing.
  /// </summary>
  [Guid("E4544C85-699D-4A40-9480-0780E46EB852")]
  public class LayoutSection : DemoSection
  {
    public LayoutSection() : base("Layout")
    {
      // RhinoLayout: Rhino's padding and spacing values. Use them instead of numbers of
      // your own so your panel matches Rhino on both Windows and Mac. The values differ per
      // platform: panel padding is 8 on Mac and 4 on Windows, so name the platform.
      var panel_padding = RhinoLayout.Padding(RhinoLayout.PaddingType.RhinoPanel);
      var panel_spacing = RhinoLayout.Spacing(RhinoLayout.SpacingType.Panel);
      var platform = Rhino.Runtime.HostUtils.RunningOnOSX ? "Mac" : "Windows";
      var values = new StaticAlignedLabel
      {
        Text = $"On {platform}: panel padding {panel_padding.Left}, spacing {panel_spacing.Width}"
      };
      AddRow(values, "rhinolayout", "RhinoLayout");

      // RhinoPanelTableLayout: a TableLayout with the panel padding and spacing already set.
      // Every section in this panel uses one.
      AddRow(
        new StaticAlignedLabel { Text = "Each section is a RhinoPanelTableLayout" },
        "rhinopaneltablelayout",
        "RhinoPanelTableLayout");

      // RhinoButtonRow: a toolbar-like row of icon buttons, packed without spacing, as in the
      // Linetypes and Macro Editor panels. It doesn't wrap; use TopRowButtonLayout for the
      // row at the top of a panel. Don't put text buttons in it: they would touch.
      var buttons = new RhinoButtonRow();
      var save = DemoRow.IconButton(ResourceIds.Svg_namedItemSaveHotSvg, "Save");
      var import = DemoRow.IconButton(ResourceIds.Svg_namedItemImportFrom3dmFileHotSvg, "Import");
      var copy = DemoRow.IconButton(ResourceIds.Svg_namedItemCopyHotSvg, "Copy");
      save.Click += (s, e) => RhinoApp.WriteLine("Save clicked");
      import.Click += (s, e) => RhinoApp.WriteLine("Import clicked");
      copy.Click += (s, e) => RhinoApp.WriteLine("Copy clicked");
      buttons.AddButton(save);
      buttons.AddButton(import);
      buttons.AddButton(copy);
      AddRow(buttons, "rhinobuttonrow", "RhinoButtonRow", true);

      // EtoCollapsibleSectionHolder: the stack of collapsible sections that makes up this
      // whole panel, the same control as Rhino's Properties panel.
      AddRow(
        new StaticAlignedLabel { Text = "These sections are in an EtoCollapsibleSectionHolder" },
        "etocollapsiblesectionholder",
        "EtoCollapsibleSectionHolder");
    }
  }
}
