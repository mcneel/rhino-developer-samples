using System;
using System.Collections.Generic;
using System.Linq;
using Eto.Drawing;
using Eto.Forms;
using Rhino.UI;
using Rhino.UI.Controls;

namespace SampleCsRhinoControls.Sections
{
  /// <summary>
  /// Base class for the sections in the Rhino Controls panel. Each section is an
  /// EtoCollapsibleSection, so the panel collapses and expands them the same way Rhino's
  /// Properties panel does.
  /// </summary>
  public abstract class DemoSection : EtoCollapsibleSection
  {
    readonly LocalizeStringPair m_caption;
    readonly RhinoPanelTableLayout m_layout;
    readonly List<Label> m_labels = new List<Label>();

    protected DemoSection(string caption)
    {
      // Plug-ins that ship translations pass the English and the localized caption here.
      m_caption = new LocalizeStringPair(caption, caption);

      // RhinoPanelTableLayout applies the padding and spacing Rhino's own panels use:
      // RhinoLayout.Padding(PaddingType.RhinoPanel) and RhinoLayout.Spacing(SpacingType.Panel).
      // The section already indents its content, so drop the left and right padding: the
      // content then lines up with the heading text instead of sitting further in.
      m_layout = new RhinoPanelTableLayout();
      var padding = m_layout.Padding;
      m_layout.Padding = new Padding(0, padding.Top, 0, padding.Bottom);
      Content = m_layout;

      // Give every label in the section the width of the widest one, so the controls
      // next to them line up in one column, as they do in Rhino's panels.
      LoadComplete += (s, e) => AlignLabels();
    }

    public override LocalizeStringPair Caption => m_caption;

    public override int SectionHeight => Content.Height;

    /// <summary>
    /// Adds a control that takes the full width of the section, with its info button.
    /// </summary>
    /// <param name="centered">True for one-line controls: centers the info button
    /// vertically. False keeps it at the top of tall controls.</param>
    protected void AddRow(Control demo, string anchor, string controlName, bool centered = false)
    {
      m_layout.Rows.Add(DemoRow.Create(demo, anchor, controlName, centered));
    }

    /// <summary>
    /// Adds a one-line control with a label in front of it, with its info button. The label
    /// is a StaticAlignedLabel and the info button is centered, so both line up with the
    /// middle of the control.
    /// </summary>
    /// <param name="stretch">True stretches the control to the width of the panel, as for
    /// text boxes and sliders. False keeps the control at its own width, left-aligned, as
    /// for buttons.</param>
    protected void AddRow(string label, Control demo, string anchor, string controlName, bool stretch = true)
    {
      var text = new StaticAlignedLabel { Text = label };
      m_labels.Add(text);
      // A button keeps its own width when its cell doesn't scale and an empty cell after
      // it takes up the rest of the row.
      var row = stretch
        ? new TableRow(text, new TableCell(demo, true))
        : new TableRow(text, new TableCell(demo, false), new TableCell(null, true));
      var labeled = new TableLayout
      {
        Spacing = RhinoLayout.Spacing(RhinoLayout.SpacingType.Panel),
        Rows = { row }
      };
      m_layout.Rows.Add(DemoRow.Create(labeled, anchor, controlName, true));
    }

    void AlignLabels()
    {
      if (m_labels.Count == 0)
        return;
      var width = m_labels.Max(l => (int)Math.Ceiling(l.GetPreferredSize(SizeF.PositiveInfinity).Width));
      foreach (var label in m_labels)
        label.Width = width;
    }
  }
}
