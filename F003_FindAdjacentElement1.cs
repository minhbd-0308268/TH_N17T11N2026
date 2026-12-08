using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class F003_FindAdjacentElement1 : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;

            // Lọc các đối tượng là dầm, cột, sàn nằm gần đối tượng đang xét
            IList<BuiltInCategory> categories = new List<BuiltInCategory>
            {
                BuiltInCategory.OST_StructuralFraming,
                BuiltInCategory.OST_StructuralColumns,
                BuiltInCategory.OST_Floors
            };
            ElementMulticategoryFilter categoryFilter = new ElementMulticategoryFilter(categories);

            foreach (ElementId elementId in ids)
            {
                Element elem = doc.GetElement(elementId);
                BoundingBoxXYZ bbx = elem.get_BoundingBox(null);
                if (bbx == null) continue;
                Outline outline = new Outline(bbx.Min, bbx.Max);
                BoundingBoxIntersectsFilter filterIntersection = new BoundingBoxIntersectsFilter(outline);
                IList<Element> Intersects =
                    new FilteredElementCollector(doc)
                    .WherePasses(filterIntersection)
                    .WherePasses(categoryFilter)
                    .WhereElementIsNotElementType().ToElements();

                StringBuilder sb = new StringBuilder("This element is a " + elem.Category.Name + ",\n")
                    .Append("The element id is:" + elem.Id + ",\n")
                    .Append("the element name is: " + elem.Name + ",\n")
                    .AppendLine("The adjacent elements are: ");
                foreach (Element eleFiltered in Intersects)
                {
                    if (eleFiltered.Id == elem.Id) continue;
                    try
                    {
                        sb.AppendLine(eleFiltered.Category.Name + "\t id:" + eleFiltered.Id + "\t name:" + eleFiltered.Name);
                    }
                    catch (Exception ex) { }
                }
                MessageBox.Show(sb.ToString());
            }
            return Result.Succeeded;
        }
    }
}
