using Rhino;
using Rhino.Commands;
using Rhino.UI;

namespace SampleCsRhinoControls
{
  /// <summary>
  /// Opens the Rhino Controls panel.
  /// </summary>
  public class SampleCsRhinoControlsCommand : Command
  {
    public override string EnglishName => "SampleCsRhinoControls";

    protected override Result RunCommand(RhinoDoc doc, RunMode mode)
    {
      Panels.OpenPanel(RhinoControlsPanel.PanelId);
      return Result.Success;
    }
  }
}
