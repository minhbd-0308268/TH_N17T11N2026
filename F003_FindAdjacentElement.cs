using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Text;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class F003_FindAdjacentElement : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;
            //for each selected element, list its adjacent elements
            foreach (ElementId elementId in ids)
            {
                //for a specific element, get the boundingbox
                Element elem = doc.GetElement(elementId);
                BoundingBoxXYZ bbx = elem.get_BoundingBox(null);
                if (bbx == null) continue;
                Outline outline = new Outline(bbx.Min, bbx.Max); //get the diagonal of the bounding box
                BoundingBoxIntersectsFilter filterIntersection = new BoundingBoxIntersectsFilter(outline);
                IList<Element> Intersects =
                    new FilteredElementCollector(doc).WherePasses(filterIntersection)
                    .WhereElementIsNotElementType().ToElements();
                StringBuilder sb = new StringBuilder("This element is a " + elem.Category.Name + ", ")
                    .Append("The element id is:" + elem.Id + ", ")
                    .Append("the element name is: " + elem.Name + ", ")
                    .AppendLine("The adjacent elements are: ");
                foreach (Element eleFiltered in Intersects)
                {
                    try
                    {
                        sb.AppendLine(eleFiltered.Category.Name + "\t id:" + eleFiltered.Id + "\t name:" + eleFiltered.Name);
                    }
                    catch (Exception ex) { }
                }
                MessageBox.Show(sb.ToString()); //print all of the adjacent elements
            }
            return Result.Succeeded;
        }
    }
}
