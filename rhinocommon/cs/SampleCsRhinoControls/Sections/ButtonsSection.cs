using System.Runtime.InteropServices;
using Rhino;
using Rhino.Resources;
using Rhino.UI.Controls;
using Rhino.UI.DialogPanels;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// Icon buttons, a lock toggle, a segmented button, a text toggle, and the add and remove
  /// buttons that sit under a list. The row of icon
  /// buttons at the top of the panel is built in RhinoControlsPanel.
  /// </summary>
  [Guid("EDA2B90B-B8EA-46B1-B8FC-9AC0A4F85CA1")]
  public class ButtonsSection : DemoSection
  {
    public ButtonsSection() : base("Buttons")
    {
      // Each button keeps its own width (stretch: false), as buttons do in Rhino's panels,
      // rather than stretching across the panel.

      // ImageButton: a flat icon button with Rhino's hover and pressed colors, for a button
      // that does one thing on a click. Create it as an ImageToolTipButton from resource ids,
      // so it follows the panel button size and the theme, and pass null for the
      // right-click tooltip. Click only fires for the left mouse button.
      var single = new ImageToolTipButton(ResourceIds.Svg_namedItemSaveHotSvg, null, "Save", null);
      single.Click += (s, e) => RhinoApp.WriteLine("ImageButton clicked");
      AddRow("ImageButton", single, "imagebutton", "ImageButton", stretch: false);

      // ImageToolTipButton: a button that does one thing on a left click and another on a
      // right click, like New Layer in the Layers panel. The last two arguments are the
      // left-click and the right-click tooltip; the tooltip shows both. Click only fires for
      // the left button, so handle MouseUp and check which button was released.
      var two_actions = new ImageToolTipButton(
        ResourceIds.Svg_namedItemImportFrom3dmFileHotSvg,
        null,
        "Import",
        "Import and replace existing items");
      two_actions.MouseUp += (s, e) =>
      {
        var replace = e.Buttons == Eto.Forms.MouseButtons.Alternate;
        RhinoApp.WriteLine(replace ? "ImageToolTipButton: import and replace" : "ImageToolTipButton: import");
      };
      AddRow("ImageToolTipButton", two_actions, "imagetooltipbutton", "ImageToolTipButton", stretch: false);

      // LockButton: a toggle between a closed and an open lock, as in the Array Curve and
      // Safe Frame settings. Each click flips Unlocked and raises UnlockedChanged. It's in
      // the Rhino.UI.DialogPanels namespace. Its icons stay 16 x 16: unlike the buttons
      // above, it doesn't follow the panel button size.
      var lock_button = new LockButton { ToolTip = "Lock the proportions" };
      lock_button.UnlockedChanged += (s, e) =>
        RhinoApp.WriteLine("LockButton: {0}", lock_button.Unlocked ? "unlocked" : "locked");
      AddRow("LockButton", lock_button, "lockbutton", "LockButton", stretch: false);

      // SegmentedButton: Eto's joined buttons, as for the text alignment in the Text panel.
      // It gives quick access to several options, three or more, like the continuity buttons
      // in GlobalEdgeContinuity or the range buttons in FilletSrf. Where space is limited, use
      // a DropDown instead.
      // SelectionMode.Single keeps one segment selected; Multiple lets each one toggle, as
      // for bold, italic and underline. A segment shows an Image or Text; icons keep it
      // narrow enough for a panel.
      var icon_size = new Eto.Drawing.Size(16, 16);
      var segmented = new Eto.Forms.SegmentedButton
      {
        SelectionMode = Eto.Forms.SegmentedSelectionMode.Single,
        Items =
        {
          new Eto.Forms.ButtonSegmentedItem { Image = Assets.Rhino.Eto.Icons.TryGet(ResourceIds.Svg_textLeftSvg, icon_size), ToolTip = "Left" },
          new Eto.Forms.ButtonSegmentedItem { Image = Assets.Rhino.Eto.Icons.TryGet(ResourceIds.Svg_textCenterSvg, icon_size), ToolTip = "Center" },
          new Eto.Forms.ButtonSegmentedItem { Image = Assets.Rhino.Eto.Icons.TryGet(ResourceIds.Svg_textRightSvg, icon_size), ToolTip = "Right" },
        },
        SelectedIndex = 0,
      };
      segmented.SelectedIndexesChanged += (s, e) =>
        RhinoApp.WriteLine("SegmentedButton: {0}", segmented.SelectedItem?.ToolTip);
      AddRow("SegmentedButton", segmented, "segmentedbutton", "SegmentedButton", stretch: false);

      // OSnapButtonToggle: the on/off text button of the Osnap and Selection Filter panels.
      // It's in the Rhino.UI.DialogPanels namespace. Setting Text also sizes the button;
      // leave OSnapMode and IsSelFilter unset to use it as a plain toggle.
      var toggle = new OSnapButtonToggle { Text = "Snap", ToolTip = "Snap to points", Checked = true };
      toggle.CheckedChanged += (s, e) => RhinoApp.WriteLine("OSnapButtonToggle: {0}", toggle.Checked);
      AddRow("OSnapButtonToggle", toggle, "osnapbuttontoggle", "OSnapButtonToggle", stretch: false);

      // AddRemoveButton: the joined + and - buttons that sit under a list.
      var add_remove = new AddRemoveButton();
      add_remove.Added += (s, e) => RhinoApp.WriteLine("AddRemoveButton: add");
      add_remove.Removed += (s, e) => RhinoApp.WriteLine("AddRemoveButton: remove");
      AddRow("AddRemoveButton", add_remove, "addremovebutton", "AddRemoveButton", stretch: false);
    }
  }
}
