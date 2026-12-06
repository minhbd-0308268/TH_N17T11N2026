using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class D001_SaveText : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;
            string modelPath = doc.PathName;
            string txtPath = !string.IsNullOrEmpty(modelPath) && !string.IsNullOrEmpty(Path.GetDirectoryName(modelPath))
                ? Path.Combine(Path.GetDirectoryName(modelPath), "Result.txt")
                : "E:\\học tập\\Bộ môn lt ứd trong xd\\LaptrinhBIM\\B9\\Result.txt";
            StreamWriter sw = new StreamWriter(txtPath);
            sw.WriteLine("Category\tId\tName\tBaseConstraint\tVolume\tArea\tLength");
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                if (elem != null)
                {
                    string category = elem.Category != null ? elem.Category.Name : "";
                    string condition = findCondition(elem, doc);
                    double volume = findVolume(elem);
                    double area = findArea(elem);
                    double length = findLength(elem);
                    sw.WriteLine(category + "\t" + elem.Id + "\t" + elem.Name + "\t" + condition + "\t" + volume + "\t" + area + "\t" + length);
                }
            }
            sw.Close();
            Process.Start(new ProcessStartInfo(txtPath) { UseShellExecute = true });
            MessageBox.Show("Đã lưu file dữ liệu các cấu kiện đã chọn thành công:\n" + txtPath);
            return Result.Succeeded;
        }

        private double findVolume(Element elem)
        {
            double volume = 0.0;
            Parameter p = elem.LookupParameter("Volume");
            if (p != null)
                volume = p.AsDouble();
            return volume;
        }

        private string findCondition(Element elem, Document doc)
        {
            string name = "";
            Parameter p = elem.LookupParameter("Base Constraint")
                       ?? elem.LookupParameter("Base Level")
                       ?? elem.LookupParameter("Reference Level")
                       ?? elem.LookupParameter("Level");
            if (p != null)
            {
                Element level = doc.GetElement(p.AsElementId());
                if (level != null)
                    name = level.Name;
            }
            return name;
        }

        private double findArea(Element elem)
        {
            double area = 0.0;
            Parameter p = elem.LookupParameter("Area");
            if (p != null)
                area = p.AsDouble();
            return area;
        }

        private double findLength(Element elem)
        {
            double length = 0.0;
            Parameter p = elem.LookupParameter("Length");
            if (p != null)
                length = p.AsDouble();
            return length;
        }
    }
}
