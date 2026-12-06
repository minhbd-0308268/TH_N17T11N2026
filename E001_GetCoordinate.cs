using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class E001_GetCoordinate : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Selection selElement = uidoc.Selection; //Cần chọn đối tượng trước

            StringBuilder strTemp = new StringBuilder();
            foreach (ElementId eleId in selElement.GetElementIds())
            {
                Element elem = doc.GetElement(eleId);
                if (elem != null && elem.Category != null)
                {
                    strTemp.AppendLine("Đây là đối tượng " + elem.Category.Name);
                    if (elem.Category.Name == "Walls" || elem.Category.Name == "Structural Columns" ||
                        elem.Category.Name == "Structural Framing" || elem.Category.Name == "Doors" ||
                        elem.Category.Name == "Windows")
                    {
                        strTemp.AppendLine(getCoordinateString(elem));
                    }
                }
            }
            MessageBox.Show(strTemp.ToString());
            return Result.Succeeded;
        }

        private string getCoordinateString(Element elem)
        {
            string position = "default";
            LocationPoint locationPoint = elem.Location as LocationPoint;
            if (locationPoint != null)
            {
                XYZ point = locationPoint.Point as XYZ;
                position = "Point" + point.ToString();
            }

            LocationCurve locationCurve = elem.Location as LocationCurve;
            if (locationCurve != null)
            {
                Line locationLine = locationCurve.Curve as Line;
                if (locationLine != null)
                {
                    XYZ startPoint = locationLine.GetEndPoint(0);
                    XYZ endPoint = locationLine.GetEndPoint(1);
                    position = "Start Point:" + startPoint.ToString() + "\nEnd Point" + endPoint.ToString();
                }
            }
            return position;
        }
    }
}
