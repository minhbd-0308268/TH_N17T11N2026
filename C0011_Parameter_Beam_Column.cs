using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;
using WinForms = System.Windows.Forms;
using Drawing = System.Drawing;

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
            List<(string Id, string Info)> columnItems = new List<(string, string)>();
            foreach (Element e1 in columnList)
            {
                string elemName = e1.Id.ToString() + "\n";
                ElementType type = doc.GetElement(e1.GetTypeId()) as ElementType;
                Parameter h1 = type != null ? (type.LookupParameter("h") ?? type.LookupParameter("H")) : null;
                double hh1 = h1 != null ? ChangeUnitFeetToMillimeter(h1.AsDouble()) : 0;
                Parameter b = type != null ? (type.LookupParameter("b") ?? type.LookupParameter("B")) : null;
                double bb1 = b != null ? ChangeUnitFeetToMillimeter(b.AsDouble()) : 0;
                Parameter volume = e1.LookupParameter("Volume");
                double vol = volume != null ? ChangeUnitCubicFeetToCubicMeter(volume.AsDouble()) : 0;
                Parameter length = e1.LookupParameter("Length");
                double len = length != null ? ChangeUnitFeetToMillimeter(length.AsDouble()) : 0;
                string detail = "h = " + hh1.ToString() + " mm\r\n"
                              + "b = " + bb1.ToString() + " mm\r\n"
                              + "Volume = " + vol.ToString() + " m3\r\n"
                              + "Length = " + len.ToString() + " mm";
                elemName = elemName + "h = " + hh1.ToString() + " mm\n";
                elemName = elemName + "b = " + bb1.ToString() + " mm\n";
                elemName = elemName + "Volume = " + vol.ToString() + " m3\n";
                elemName = elemName + "Length = " + len.ToString() + " mm\n";
                columnItems.Add((e1.Id.ToString(), detail));
                output.Append(elemName);
                output.AppendLine();
            }

            string modelPath = doc.PathName;
            string txtPath = !string.IsNullOrEmpty(modelPath) && !string.IsNullOrEmpty(Path.GetDirectoryName(modelPath))
                ? Path.Combine(Path.GetDirectoryName(modelPath), "Result_Columns.txt")
                : "E:\\học tập\\Bộ môn lt ứd trong xd\\LaptrinhBIM\\B9\\Result_Columns.txt";
            using (StreamWriter sw = new StreamWriter(txtPath))
            {
                sw.Write(output.ToString());
            }

            Process.Start(new ProcessStartInfo(txtPath) { UseShellExecute = true });
            ShowResizableDialog("Thông tin Structural Columns", "Các Structural Column đã chọn: " + columnList.Count(), columnItems, txtPath);
            return Result.Succeeded;
        }

        private static void ShowResizableDialog(string title, string headerText, List<(string Id, string Info)> items, string txtPath)
        {
            using WinForms.Form form = new WinForms.Form();
            form.Text = title;
            form.StartPosition = WinForms.FormStartPosition.CenterScreen;
            form.FormBorderStyle = WinForms.FormBorderStyle.Sizable;
            form.Size = new Drawing.Size(720, 480);
            form.MinimumSize = new Drawing.Size(340, 260);

            WinForms.Label lblHeader = new WinForms.Label
            {
                Text = headerText,
                Dock = WinForms.DockStyle.Top,
                Height = 32,
                Padding = new WinForms.Padding(10, 8, 10, 0),
                Font = new Drawing.Font("Segoe UI", 10F, Drawing.FontStyle.Bold)
            };

            WinForms.FlowLayoutPanel flowPanel = new WinForms.FlowLayoutPanel
            {
                Dock = WinForms.DockStyle.Fill,
                FlowDirection = WinForms.FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = true,
                Padding = new WinForms.Padding(8)
            };

            foreach (var item in items)
            {
                WinForms.GroupBox card = new WinForms.GroupBox
                {
                    Text = "ID: " + item.Id,
                    Width = 210,
                    Height = 115,
                    Margin = new WinForms.Padding(6),
                    Padding = new WinForms.Padding(8, 4, 8, 6),
                    Font = new Drawing.Font("Segoe UI", 9F, Drawing.FontStyle.Bold)
                };

                WinForms.TextBox txtInfo = new WinForms.TextBox
                {
                    Text = item.Info,
                    Multiline = true,
                    ReadOnly = true,
                    BorderStyle = WinForms.BorderStyle.None,
                    Dock = WinForms.DockStyle.Fill,
                    BackColor = Drawing.SystemColors.Control,
                    Font = new Drawing.Font("Segoe UI", 9F, Drawing.FontStyle.Regular),
                    TabStop = false
                };

                card.Controls.Add(txtInfo);
                flowPanel.Controls.Add(card);
            }

            WinForms.Panel bottomPanel = new WinForms.Panel
            {
                Dock = WinForms.DockStyle.Bottom,
                Height = 44,
                Padding = new WinForms.Padding(10, 8, 10, 8)
            };

            WinForms.Label lblPath = new WinForms.Label
            {
                Text = "Đã xuất file: " + txtPath,
                Dock = WinForms.DockStyle.Fill,
                AutoEllipsis = true,
                TextAlign = Drawing.ContentAlignment.MiddleLeft
            };

            WinForms.Button btnOk = new WinForms.Button
            {
                Text = "OK",
                DialogResult = WinForms.DialogResult.OK,
                Dock = WinForms.DockStyle.Right,
                Width = 85
            };

            bottomPanel.Controls.Add(lblPath);
            bottomPanel.Controls.Add(btnOk);

            form.AcceptButton = btnOk;
            form.Controls.Add(flowPanel);
            form.Controls.Add(lblHeader);
            form.Controls.Add(bottomPanel);
            form.ShowDialog();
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
