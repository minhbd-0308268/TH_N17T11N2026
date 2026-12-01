using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class C003_SetParameterValue : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Autodesk.Revit.UI.Selection.Selection selElment = uidoc.Selection;
            Autodesk.Revit.DB.Document doc = uidoc.Document;
            Transaction trans2 = new Transaction(doc);
            trans2.Start("set values for parameters");
            int k = 1;
            foreach (ElementId eleId in selElment.GetElementIds())
            {
                Element ele = doc.GetElement(eleId);
                this.setMark(k, eleId, doc);
                k++;
            }
            trans2.Commit();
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
    }
}
