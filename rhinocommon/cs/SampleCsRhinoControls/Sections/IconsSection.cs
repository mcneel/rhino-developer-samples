using System.Runtime.InteropServices;
using Rhino;
using Rhino.Resources;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// A selection of Rhino's own icons that suit plug-in panels.
  /// </summary>
  [Guid("C5DC791B-0FD3-44F1-8AB9-4F24CE13A3F5")]
  public class IconsSection : DemoSection
  {
    /// <summary>
    /// General-purpose icons from Rhino.Resources.ResourceIds. Rhino's command and panel
    /// icons are in the same list, but they stand for Rhino features, so don't reuse them
    /// for something else.
    /// </summary>
    static readonly (string Id, string Name)[] g_icons =
    {
      (ResourceIds.PlusCircleSvg, nameof(ResourceIds.PlusCircleSvg)),
      (ResourceIds.RemoveObjectsSvg, nameof(ResourceIds.RemoveObjectsSvg)),
      (ResourceIds.Svg_namedItemDeleteHotSvg, nameof(ResourceIds.Svg_namedItemDeleteHotSvg)),
      (ResourceIds.Svg_namedItemUpHotSvg, nameof(ResourceIds.Svg_namedItemUpHotSvg)),
      (ResourceIds.Svg_namedItemDownHotSvg, nameof(ResourceIds.Svg_namedItemDownHotSvg)),
      (ResourceIds.Svg_namedItemCopyHotSvg, nameof(ResourceIds.Svg_namedItemCopyHotSvg)),
      (ResourceIds.Svg_namedItemPasteHotSvg, nameof(ResourceIds.Svg_namedItemPasteHotSvg)),
      (ResourceIds.Svg_namedItemSaveHotSvg, nameof(ResourceIds.Svg_namedItemSaveHotSvg)),
      (ResourceIds.Svg_namedItemRestoreHotSvg, nameof(ResourceIds.Svg_namedItemRestoreHotSvg)),
      (ResourceIds.Svg_namedItemImportFrom3dmFileHotSvg, nameof(ResourceIds.Svg_namedItemImportFrom3dmFileHotSvg)),
      (ResourceIds.Svg_namedItemPropertiesHotSvg, nameof(ResourceIds.Svg_namedItemPropertiesHotSvg)),
      (ResourceIds.Svg_namedItemHelpSvg, nameof(ResourceIds.Svg_namedItemHelpSvg)),
      (ResourceIds.Svg_PanelsHamburgerSvg, nameof(ResourceIds.Svg_PanelsHamburgerSvg)),
      (ResourceIds.Svg_PanelsSearchSvg, nameof(ResourceIds.Svg_PanelsSearchSvg)),
      (ResourceIds.FilterMenuBlueSvg, nameof(ResourceIds.FilterMenuBlueSvg)),
      (ResourceIds.GearSvg, nameof(ResourceIds.GearSvg)),
      (ResourceIds.RefreshSvg, nameof(ResourceIds.RefreshSvg)),
      (ResourceIds.BackSvg, nameof(ResourceIds.BackSvg)),
      (ResourceIds.ForwardSvg, nameof(ResourceIds.ForwardSvg)),
      (ResourceIds.UpSvg, nameof(ResourceIds.UpSvg)),
      (ResourceIds.DownSvg, nameof(ResourceIds.DownSvg)),
      (ResourceIds.Svg_LockSmallClosedSvg, nameof(ResourceIds.Svg_LockSmallClosedSvg)),
      (ResourceIds.Svg_LockSmallOpenSvg, nameof(ResourceIds.Svg_LockSmallOpenSvg)),
      (ResourceIds.OnSvg, nameof(ResourceIds.OnSvg)),
      (ResourceIds.OffSvg, nameof(ResourceIds.OffSvg)),
      (ResourceIds.CheckSvg, nameof(ResourceIds.CheckSvg)),
      (ResourceIds.CheckPassSvg, nameof(ResourceIds.CheckPassSvg)),
      (ResourceIds.CheckFailSvg, nameof(ResourceIds.CheckFailSvg)),
      (ResourceIds.Svg_WarningSvg, nameof(ResourceIds.Svg_WarningSvg)),
      (ResourceIds.Svg_pickSvg, nameof(ResourceIds.Svg_pickSvg)),
    };

    public IconsSection() : base("Rhino Icons")
    {
      // TopRowButtonLayout sizes the buttons to the panel button size in Rhino's settings
      // and wraps them to the width of the panel, so it works for a gallery too.
      // Hover an icon to see its ResourceIds name; click it to print the name.
      var grid = new TopRowButtonLayout { ItemPadding = 0 };
      foreach (var (id, name) in g_icons)
      {
        var button = DemoRow.IconButton(id, name);
        button.Click += (s, e) => RhinoApp.WriteLine("Rhino.Resources.ResourceIds.{0}", name);
        grid.Items.Add(button);
      }
      AddRow(grid, "rhino-icons", "Rhino icons");
    }
  }
}
