using System.Runtime.InteropServices;
using Eto.Forms;
using Rhino.UI;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// Panels that group other controls: a heading with indented content, an indent for
  /// dependent options, and a border.
  /// </summary>
  [Guid("82682BCB-834C-4402-8501-5283BF61AE82")]
  public class GroupingSection : DemoSection
  {
    public GroupingSection() : base("Grouping")
    {
      // RhinoGroupBox: a LabelSeparator heading with its content indented below it.
      // Rhino uses this instead of a framed GroupBox.
      var group = new RhinoGroupBox(RhinoLayout.SpacingType.Panel)
      {
        Text = "Group",
        Content = new CheckBox { Text = "Option in a group" }
      };
      AddRow(group, "rhinogroupbox", "RhinoGroupBox");

      // RhinoIndentedPanel: indents its content by Rhino's standard indent, for options
      // that depend on the one above them.
      var parent_option = new CheckBox { Text = "Parent option", Checked = true };
      var child_option = new CheckBox { Text = "Dependent option" };
      parent_option.CheckedChanged += (s, e) => child_option.Enabled = parent_option.Checked == true;
      var indented = new TableLayout
      {
        Spacing = RhinoLayout.Spacing(RhinoLayout.SpacingType.Panel),
        Rows = { parent_option, new RhinoIndentedPanel { Content = child_option } }
      };
      AddRow(indented, "rhinoindentedpanel", "RhinoIndentedPanel");

      // PanelWithBorder: a panel with a one-pixel border, like the frame around a list.
      // On Windows it takes Rhino's border and content colors itself. On Mac set both:
      // BorderColor fills the whole panel, and BackgroundColor covers it inside the border.
      // Its Padding is the border thickness, so put any padding on the content instead.
      var bordered = new PanelWithBorder
      {
        BorderColor = ThemeSettings.Content.Entry.Enabled.Border,
        BackgroundColor = ThemeSettings.Content.Background,
        Content = new Panel
        {
          Padding = RhinoLayout.Padding(RhinoLayout.PaddingType.RhinoPanel),
          Content = new Label { Text = "Content with a border" }
        }
      };
      AddRow(bordered, "panelwithborder", "PanelWithBorder");
    }
  }
}
