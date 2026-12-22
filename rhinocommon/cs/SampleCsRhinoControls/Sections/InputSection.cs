using System.Runtime.InteropServices;
using Eto.Drawing;
using Rhino;
using Rhino.UI;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// Check boxes, radio buttons, sliders, number fields, color pickers and a text box with
  /// placeholder text.
  /// </summary>
  [Guid("F1D91F56-A151-4C9F-9187-777F16146EDF")]
  public class InputSection : DemoSection
  {
    public InputSection() : base("Input")
    {
      // CheckBox: Eto's own check box. Rhino has no check box of its own; the Rhino style
      // makes Eto's look right. As in Rhino's panels, the box comes first and its text
      // after it, with no separate label in front. Stack check boxes vertically, one per
      // row, rather than next to each other.
      var spacing = RhinoLayout.Spacing(RhinoLayout.SpacingType.Panel);
      var check_boxes = new Eto.Forms.StackLayout { Spacing = spacing.Height };
      foreach (var (text, on) in new[] { ("Show edges", true), ("Show isocurves", false) })
      {
        var check_box = new Eto.Forms.CheckBox { Text = text, Checked = on };
        check_box.CheckedChanged += (s, e) => RhinoApp.WriteLine("CheckBox {0}: {1}", text, check_box.Checked);
        check_boxes.Items.Add(check_box);
      }
      AddRow(check_boxes, "checkbox", "CheckBox");

      // RadioButtonList: Eto's radio buttons, for a choice of two or three options. Stack
      // them vertically, like check boxes. For quick access to more options, use a
      // SegmentedButton; where space is limited, a DropDown.
      var radio_buttons = new Eto.Forms.RadioButtonList
      {
        Orientation = Eto.Forms.Orientation.Vertical,
        Spacing = spacing,
        Items = { "Wireframe", "Shaded", "Rendered" },
        SelectedIndex = 1,
      };
      radio_buttons.SelectedIndexChanged += (s, e) =>
        RhinoApp.WriteLine("RadioButtonList: {0}", radio_buttons.SelectedValue);
      AddRow(radio_buttons, "radiobuttonlist", "RadioButtonList");

      // Slider: the slider with a number field used in the Zebra panel.
      // The second argument adds a % sign to the number.
      // A Slider keeps its bar at the top of the height it gets. Center it vertically, with
      // an empty row above and below, so it lines up with the label and the info button.
      var slider = new Slider(null, false) { Value1 = 50, Decimals = 0 };
      AddRow("Slider", DemoRow.CenterVertically(slider), "slider", "Slider");

      var percent = new Slider(null, true) { Value1 = 25 };
      AddRow("Percentage", DemoRow.CenterVertically(percent), "slider", "Slider");

      // NumericUpDownWithUnitParsing: a number field that understands units and math.
      // Type "1in" or "2*3" and it converts the input to the unit system you set.
      var distance = new NumericUpDownWithUnitParsing
      {
        Value = 10,
        DecimalPlaces = 2,
        MinValue = 0,
        MaxValue = 1000
      };
      distance.SetFormatUnitSystem(UnitSystem.Millimeters, DistanceDisplayMode.Decimal);
      AddRow("Distance", distance, "numericupdownwithunitparsing", "NumericUpDownWithUnitParsing");

      // DisplayAndPrintColorPicker: the display and print color swatches from the
      // Properties panel, with By Layer, By Object and the other color sources.
      var color = new DisplayAndPrintColorPicker
      {
        PickerMode = DisplayAndPrintColorPickerMode.Dual,
        DisplaySourceMode = DisplayAndPrintColorSourceMode.ByLayer,
        PrintSourceMode = DisplayAndPrintColorSourceMode.Color,
        PrintColor = Colors.Black
      };
      AddRow("Color", color, "displayandprintcolorpicker", "DisplayAndPrintColorPicker");

      // RichTextAreaWithAlternateText: a rich text box that shows placeholder text,
      // such as "(varies)", until the user types.
      var notes = new RichTextAreaWithAlternateText { Height = 60 };
      notes.AlternateTextArea.Text = "Type notes here";
      AddRow(notes, "richtextareawithalternatetext", "RichTextAreaWithAlternateText");
    }
  }
}
