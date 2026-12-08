using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class F002_WallGeometry : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                Wall wall = elem as Wall;
                if (wall != null)
                    getFacesAndEdges(wall);
            }
            return Result.Succeeded;
        }

        private void getFacesAndEdges(Wall wall)
        {
            // set the related parameters for the level of information,
            //we will use default value here
            Options opt = new Options();
            //Phương thức này sẽ giúp lấy các đối tượng hình học của tường, bao gồm solid, face, Line
            GeometryElement geomElem = wall.get_Geometry(opt);

            foreach (GeometryObject geomObj in geomElem)
            {
                //for each geomerty object, get solids
                Solid geomSolid = geomObj as Solid;
                if (geomSolid != null)
                {
                    //each solid will contain faces and edges, we will count for the number and the area
                    int faces = 0;
                    int edges = 0;
                    foreach (Face geomFace in geomSolid.Faces)
                    {
                        faces++;
                    }
                    foreach (Edge geomEdge in geomSolid.Edges)
                        edges++;
                    StringBuilder sb = new StringBuilder();
                    sb.Append("Bức tường này gồm có ").Append(edges).Append(" cạnh và ").Append(faces).Append(" mặt");

                    MessageBox.Show(sb.ToString());
                }
            }
        }
    }
}
