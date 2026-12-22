using Rhino.PlugIns;
using Rhino.UI;

namespace SampleCsRhinoControls
{
  /// <summary>
  /// Registers the "Rhino Controls" panel. Open it with the SampleCsRhinoControls command,
  /// or from the panel menu.
  /// </summary>
  public class SampleCsRhinoControlsPlugIn : PlugIn
  {
    public SampleCsRhinoControlsPlugIn()
    {
      Instance = this;
    }

    public static SampleCsRhinoControlsPlugIn Instance { get; private set; }

    public override PlugInLoadTime LoadTime => PlugInLoadTime.AtStartup;

    protected override LoadReturnCode OnLoad(ref string errorMessage)
    {
      // The panel icon is an SVG embedded in this assembly. Pass null as the assembly to
      // use one of Rhino's own icons instead, for example Rhino.Resources.ResourceIds.Svg_StarSvg.
      Panels.RegisterPanel(
        this,
        typeof(RhinoControlsPanel),
        "Rhino Controls",
        typeof(SampleCsRhinoControlsPlugIn).Assembly,
        "SampleCsRhinoControls.Resources.RhinoControlsPanel.svg",
        PanelType.System);
      return LoadReturnCode.Success;
    }
  }
}
