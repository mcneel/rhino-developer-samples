using System.Runtime.InteropServices;
using Eto.Drawing;
using Eto.Forms;
using Rhino;
using Rhino.UI;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// A Rhino viewport in a window of your own.
  /// </summary>
  [Guid("046017D5-4D88-4B72-B869-0EB88DDCD875")]
  public class ViewportSection : DemoSection
  {
    public ViewportSection() : base("Viewport")
    {
      var open = new Button { Text = "Open Viewport Window" };
      open.Click += (s, e) => ShowViewportWindow();
      AddRow(open, "viewportcontrol", "ViewportControl");
    }

    static void ShowViewportWindow()
    {
      // ViewportControl shows the active document.
      var doc = RhinoDoc.ActiveDoc;
      if (doc == null)
        return;

      // ViewportControl: a live Rhino viewport that users can rotate, pan and zoom like any
      // other viewport. It has no size of its own, so size the window. It draws in forms and
      // dialogs; inside an EtoCollapsibleSectionHolder it stays blank.
      var viewport = new ViewportControl();

      var form = new Form
      {
        Title = "ViewportControl",
        Padding = RhinoLayout.Padding(RhinoLayout.PaddingType.Dialog),
        Resizable = true,
        ClientSize = new Size(340, 260),
        Content = viewport
      };
      form.UseRhinoStyle();
      form.Show(doc);
    }
  }
}
