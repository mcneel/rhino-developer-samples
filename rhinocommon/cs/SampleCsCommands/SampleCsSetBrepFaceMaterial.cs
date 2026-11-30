
using Rhino;
using Rhino.Commands;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Input;
using Rhino.Input.Custom;
using Rhino.Render;
using System.Collections.Generic;

// This sample will only work in Rhino 7.15 upwards.

namespace SampleCsCommands
{
  public class SampleCsSetBrepFaceMaterial : Command
  {
    public SampleCsSetBrepFaceMaterial() { }

    public override string EnglishName { get { return "SampleCsSetBrepFaceMaterial"; } }

    protected override Result RunCommand(RhinoDoc doc, RunMode mode)
    {
      var go = new GetObject();
      go.SetCommandPrompt("Select a whole brep object to set face materials to");
      go.GeometryFilter = ObjectType.Brep;
      if (go.Get() != GetResult.Object)
        return go.CommandResult();

      // Get the selected object. We need it to be a brep for this example.
      var obj = go.Object(0).Object();
      if (obj is ExtrusionObject)
      {
        RhinoApp.WriteLine("The selected object is an extrusion. Try running ConvertExtrusion and then run this command again");
        return Result.Failure;
      }

      if (!(obj is BrepObject brepObject))
      {
        RhinoApp.WriteLine("The selected object is not a brep object");
        return Result.Failure;
      }

      // Assigning a material replaces the object in the document so that the change can be
      // undone, which leaves any geometry fetched from it stale. The face count is therefore
      // taken now, and the faces are named afterwards by component index rather than by
      // holding on to the brep.
      var object_id = brepObject.Id;
      var face_count = brepObject.BrepGeometry.Faces.Count;

      // Create a red render material and attach it to the document.
      var red_rhino_material = new Material { DiffuseColor = System.Drawing.Color.Red };
      var red_render_material = RenderMaterial.CreateBasicMaterial(red_rhino_material, doc);
      doc.RenderMaterials.Add(red_render_material);

      // Create a blue render material and attach it to the document.
      var blue_rhino_material = new Material { DiffuseColor = System.Drawing.Color.Blue };
      var blue_render_material = RenderMaterial.CreateBasicMaterial(blue_rhino_material, doc);
      doc.RenderMaterials.Add(blue_render_material);

      // Change the object material to the blue material. Remove discards any materials the
      // faces are already using, so that the faces this command leaves alone show the blue
      // one. Without it, a face that already has a material of its own keeps it and the
      // result depends on what the object looked like beforehand.
      using (var brep_ref = new ObjRef(doc, object_id))
      {
        blue_render_material.AssignTo(new[] { brep_ref },
                                      RenderMaterial.AssignToSubFaceChoices.Remove,
                                      RenderMaterial.AssignToBlockChoices.Never, false);
      }

      // Set every second face to the red material. A face takes a material of its own; there
      // is no need to put anything on the object's material. They are assigned in one call so
      // that the command is a single undo record.
      var face_refs = new List<ObjRef>();
      for (int i = 0; i < face_count; i += 2)
      {
        face_refs.Add(new ObjRef(doc, object_id, new ComponentIndex(ComponentIndexType.BrepFace, i)));
      }

      red_render_material.AssignTo(face_refs,
                                   RenderMaterial.AssignToSubFaceChoices.Keep,
                                   RenderMaterial.AssignToBlockChoices.Never, false);

      foreach (var face_ref in face_refs)
      {
        face_ref.Dispose();
      }

      doc.Views.Redraw();

      return Result.Success;
    }
  }
}
