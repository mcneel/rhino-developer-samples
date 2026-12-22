using Eto.Forms;
using Rhino.Resources;
using Rhino.UI;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls
{
  /// <summary>
  /// Helpers shared by every section: Rhino icon buttons, and the info button that opens the
  /// developer docs for the control next to it.
  /// </summary>
  internal static class DemoRow
  {
    /// <summary>
    /// The guide that documents every control in this panel. Each control has its own
    /// heading there, and the info button jumps to it.
    /// </summary>
    public const string GuideUrl = "https://developer.rhino3d.com/guides/eto/rhino-specific/controls/";

    /// <summary>
    /// Creates an icon button from Rhino resource ids. Rhino.Resources.ResourceIds lists them.
    /// Use this ImageToolTipButton constructor rather than new ImageButton { Image = ... }:
    /// with resource ids the button sizes its icons to the panel button size in Rhino's
    /// settings, and reloads them when that size or the light or dark theme changes.
    /// </summary>
    public static ImageToolTipButton IconButton(string resourceId, string toolTip, string disabledResourceId = null) =>
      new ImageToolTipButton(resourceId, disabledResourceId, toolTip, null);

    /// <summary>
    /// The button that sits to the right of each control and opens its documentation.
    /// </summary>
    /// <param name="anchor">The heading id on the guide page, for example "imagebutton".</param>
    /// <param name="controlName">The class name, used in the tooltip.</param>
    /// <param name="centered">True to center the button vertically, for one-line rows.
    /// False keeps it at the top of tall rows, like the help buttons in Rhino's panels.</param>
    public static Control InfoButton(string anchor, string controlName, bool centered)
    {
      var button = IconButton(ResourceIds.Svg_namedItemHelpSvg, $"Developer docs for {controlName}");
      button.Click += (s, e) => Application.Instance.Open(GuideUrl + "#" + anchor);
      return centered ? CenterVertically(button) : new TableLayout { Rows = { new TableRow(button), null } };
    }

    /// <summary>
    /// Centers a control vertically in the height its row gets, with an empty row above and
    /// below it. Use it for controls that stay at the top of their cell, such as Slider, so
    /// they line up with the label and buttons next to them.
    /// </summary>
    public static TableLayout CenterVertically(Control control) =>
      new TableLayout { Rows = { null, new TableRow(control), null } };

    /// <summary>
    /// One row in a section: the demo control on the left, taking the free width, and its
    /// info button on the right.
    /// </summary>
    public static TableLayout Create(Control demo, string anchor, string controlName, bool centered = false)
    {
      return new TableLayout
      {
        Spacing = RhinoLayout.Spacing(RhinoLayout.SpacingType.Panel),
        Rows =
        {
          new TableRow(new TableCell(demo, true), new TableCell(InfoButton(anchor, controlName, centered), false))
        }
      };
    }
  }
}
