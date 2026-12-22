using System.Runtime.InteropServices;
using Eto.Forms;
using Rhino;
using Rhino.Resources;
using Rhino.UI.Controls;
using SampleCsRhinoControls.Sections;

namespace SampleCsRhinoControls
{
  /// <summary>
  /// A panel that shows the public controls in Rhino.UI.Controls. Every control has an info
  /// button next to it that opens its section in the developer guide.
  /// </summary>
  [Guid("0D418BE6-6847-490E-ABFA-246921B01048")]
  public class RhinoControlsPanel : Panel
  {
    /// <summary>
    /// Provide easy access to the RhinoControlsPanel.GUID
    /// </summary>
    public static System.Guid PanelId => typeof(RhinoControlsPanel).GUID;

    public RhinoControlsPanel()
    {
      // EtoCollapsibleSectionHolder stacks the sections, draws their headers, scrolls when
      // they don't fit, and remembers which sections the user collapsed.
      var holder = new EtoCollapsibleSectionHolder();
      holder.Add(new ButtonsSection());
      holder.Add(new LabelsSection());
      holder.Add(new InputSection());
      holder.Add(new GroupingSection());
      holder.Add(new LayoutSection());
      holder.Add(new IconsSection());
      holder.Add(new ViewportSection());

      // Like Rhino's own panels, the row of icon buttons sits above the sections and stays
      // put while they scroll. The sections' row scales, so it takes the rest of the height.
      var sections_row = new TableRow(holder) { ScaleHeight = true };
      Content = new RhinoPanelTableLayout
      {
        Rows =
        {
          new TableLayout { Rows = { CreateTopRow(), sections_row } }
        }
      };
    }

    static Control CreateTopRow()
    {
      // TopRowButtonLayout: the icon row at the top of the Layers, Layouts and Rendering
      // panels. It uses the panel button size from Rhino's settings and wraps when the panel
      // is narrow. Set ItemPadding to 0 to pack the icons like Rhino does.
      var add = DemoRow.IconButton(ResourceIds.PlusCircleSvg, "Add", ResourceIds.PlusCircleGraySvg);
      var remove = DemoRow.IconButton(ResourceIds.RemoveObjectsSvg, "Remove");
      var delete = DemoRow.IconButton(ResourceIds.Svg_namedItemDeleteHotSvg, "Delete", ResourceIds.Svg_namedItemDeleteGraySvg);
      var up = DemoRow.IconButton(ResourceIds.Svg_namedItemUpHotSvg, "Move Up", ResourceIds.Svg_namedItemUpGraySvg);
      var down = DemoRow.IconButton(ResourceIds.Svg_namedItemDownHotSvg, "Move Down", ResourceIds.Svg_namedItemDownGraySvg);
      var restore = DemoRow.IconButton(ResourceIds.Svg_namedItemRestoreHotSvg, "Restore Defaults");

      // A disabled button shows its disabled icon, the gray version.
      down.Enabled = false;

      foreach (var (button, name) in new[] { (add, "Add"), (remove, "Remove"), (delete, "Delete"), (up, "Move Up"), (down, "Move Down"), (restore, "Restore Defaults") })
        button.Click += (s, e) => RhinoApp.WriteLine("{0} clicked", name);

      var toolbar = new TopRowButtonLayout
      {
        ItemPadding = 0,
        Items = { add, remove, delete, up, down, restore }
      };
      return DemoRow.Create(toolbar, "toprowbuttonlayout", "TopRowButtonLayout", true);
    }
  }
}
