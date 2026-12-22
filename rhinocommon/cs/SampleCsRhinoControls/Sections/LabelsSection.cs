using System.Runtime.InteropServices;
using Eto.Forms;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// Headings, dividers and labels.
  /// </summary>
  [Guid("F8E76CA2-94CD-49F0-B0D8-DAAFBE79D792")]
  public class LabelsSection : DemoSection
  {
    public LabelsSection() : base("Labels and Dividers")
    {
      // LabelSeparator: a heading followed by a line, used to group fields in a panel.
      // It draws the line halfway down its height but keeps the text at the top, so give it
      // its natural height: in a row with taller controls, such as the info button here,
      // center it vertically instead of letting it stretch.
      var separator = new LabelSeparator { Text = "Heading" };
      AddRow(DemoRow.CenterVertically(separator), "labelseparator", "LabelSeparator", true);

      // Divider: a line in Rhino's border color. It draws horizontally when it is wider
      // than it is tall, and vertically otherwise.
      var divider = new Divider { Height = 9 };
      AddRow(divider, "divider", "Divider", true);

      // StaticAlignedLabel: a Label that is vertically centered, so it lines up with the
      // text box or drop-down next to it.
      var label = new StaticAlignedLabel { Text = "Vertically centered label" };
      AddRow(label, "staticalignedlabel", "StaticAlignedLabel", true);
    }
  }
}
