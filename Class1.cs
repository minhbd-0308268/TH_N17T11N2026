using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using System;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class Class1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Selection selElement = uidoc.Selection; //Cần chọn đối tượng trước

            Transaction trans2 = new Transaction(doc);
            trans2.Start("set values for parameters");
            StringBuilder strTemp = new StringBuilder();
            int k = 1;
            foreach (ElementId eleId in selElement.GetElementIds())
            {
                Element elem = doc.GetElement(eleId);
                this.setMark(k, eleId, doc);
                k++;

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
            trans2.Commit();
            MessageBox.Show(strTemp.ToString());
            MessageBox.Show("Set dữ liệu thành công");
            return Result.Succeeded;
        }

        public void setMark(int k, ElementId eleId, Document doc)
        {
            string message = "Đây là đối tượng thứ " + k + " đã được lựa chọn";
            Element ele = doc.GetElement(eleId);
            foreach (Parameter para in ele.Parameters)
            {
                if (para.Definition.Name == "Note")
                {
                    try
                    {
                        para.Set(message);
                    }
                    catch (Exception ex) { }
                }
            }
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
