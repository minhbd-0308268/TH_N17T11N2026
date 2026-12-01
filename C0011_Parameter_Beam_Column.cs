using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class C0011_Parameter_Beam_Column : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            ICollection<ElementId> selectedIds = uidoc.Selection.GetElementIds();
            if (selectedIds.Count == 0)
            {
                MessageBox.Show("Chưa có đối tượng Structural Column nào được chọn!");
                return Result.Succeeded;
            }
            FilteredElementCollector collector = new FilteredElementCollector(doc, selectedIds);
            ElementCategoryFilter filter = new ElementCategoryFilter(BuiltInCategory.OST_StructuralColumns);
            IList<Element> columnList = collector.WherePasses(filter).WhereElementIsNotElementType().ToElements();
            StringBuilder output = new StringBuilder("Các Structural Column đã chọn :" + columnList.Count() + "\r\n");
            foreach (Element e1 in columnList)
            {
                string elemName = e1.Id.ToString() + "\n";
                ElementType type = doc.GetElement(e1.GetTypeId()) as ElementType;
                Parameter h1 = type.LookupParameter("h");
                double hh1 = ChangeUnitFeetToMillimeter(h1.AsDouble());
                Parameter b = type.LookupParameter("b");
                double bb1 = ChangeUnitFeetToMillimeter(b.AsDouble());
                Parameter volume = e1.LookupParameter("Volume");
                double vol = volume != null ? ChangeUnitCubicFeetToCubicMeter(volume.AsDouble()) : 0;
                Parameter length = e1.LookupParameter("Length");
                double len = length != null ? ChangeUnitFeetToMillimeter(length.AsDouble()) : 0;
                elemName = elemName + "h = " + hh1.ToString() + " mm\n";
                elemName = elemName + "b = " + bb1.ToString() + " mm\n";
                elemName = elemName + "Volume = " + vol.ToString() + " m3\n";
                elemName = elemName + "Length = " + len.ToString() + " mm\n";
                output.Append(elemName);
                output.AppendLine();
            }

            string modelPath = doc.PathName;
            string txtPath = !string.IsNullOrEmpty(modelPath)
                ? modelPath.Replace(doc.Title + ".rvt", "Result_Columns.txt")
                : "E:\\học tập\\Bộ môn lt ứd trong xd\\LaptrinhBIM\\B9\\Result_Columns.txt";
            using (StreamWriter sw = new StreamWriter(txtPath))
            {
                sw.Write(output.ToString());
            }

            Process.Start(new ProcessStartInfo(txtPath) { UseShellExecute = true });
            MessageBox.Show(output.ToString() + "\nĐã xuất file: " + txtPath);
            return Result.Succeeded;
        }

        static double ChangeUnitFeetToMillimeter(double Value)
        {
            double value;
            value = Math.Round(UnitUtils.Convert(Value, UnitTypeId.Feet, UnitTypeId.Millimeters), 2);
            return value;
        }

        static double ChangeUnitCubicFeetToCubicMeter(double Value)
        {
            double value;
            value = Math.Round(UnitUtils.Convert(Value, UnitTypeId.CubicFeet, UnitTypeId.CubicMeters), 3);
            return value;
        }
    }
}
