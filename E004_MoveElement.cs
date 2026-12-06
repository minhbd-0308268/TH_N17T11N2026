using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class E004_MoveElement : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            StringBuilder sb = new StringBuilder();
            Transaction trans = new Transaction(doc);
            trans.Start("Move selected elements");
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                XYZ translationVector = new XYZ(10, 10, 0);
                sb.AppendLine(moveElement(doc, elem, translationVector));
            }
            trans.Commit();
            MessageBox.Show(sb.ToString());
            return Result.Succeeded;
        }

        private string moveElement(Document doc, Element elem, XYZ translationVector)
        {
            StringBuilder sb = new StringBuilder(); //Ghi lại thông tin chuyển đổi
            LocationPoint ptLocation = null;
            LocationCurve lineLocation = null;

            FamilyInstance fm = elem as FamilyInstance;
            if (fm != null)
            {
                ptLocation = fm.Location as LocationPoint;
                lineLocation = fm.Location as LocationCurve;
            }
            Wall wall = elem as Wall;
            if (wall != null)
            {
                lineLocation = wall.Location as LocationCurve;
            }
            if (ptLocation != null) //Đối tượng là column, Door
            {
                XYZ oldPlace = ptLocation.Point;
                ptLocation.Move(translationVector);
                XYZ newplace = ptLocation.Point;
                sb.AppendLine("Tọa độ TRƯỚC KHI dịch chuyển:");
                sb.AppendLine(oldPlace.ToString());
                sb.AppendLine("Tọa độ SAU KHI dịch chuyển:");
                sb.AppendLine(newplace.ToString());
            }
            else if (lineLocation != null)
            {
                Line line = lineLocation.Curve as Line;
                if (line != null)
                {
                    XYZ oldPlace1 = line.GetEndPoint(0);
                    XYZ oldPlace2 = line.GetEndPoint(1);

                    lineLocation.Move(translationVector);
                    Line line1 = lineLocation.Curve as Line;

                    XYZ newplace1 = line1.GetEndPoint(0);
                    XYZ newplace2 = line1.GetEndPoint(1);

                    sb.AppendLine("Tạo độ của điểm start point TRƯỚC KHI di chuyển:");
                    sb.AppendLine(oldPlace1.ToString());
                    sb.AppendLine("Tạo độ của điểm start point SAU KHI di chuyển:");
                    sb.AppendLine(newplace1.ToString());

                    sb.AppendLine("Tọa độ của điểm end point TRƯỚC KHI di chuyển:");
                    sb.AppendLine(oldPlace2.ToString());
                    sb.AppendLine("Tọa độ của điểm end point SAU KHI di chuyển:");
                    sb.AppendLine(newplace2.ToString());
                }
            }
            return sb.ToString();
        }
    }
}
