using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class F001_HighlightColumnBeam : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            message = "Please check the highlighted columns and beams";
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            ICollection<ElementId> ids = uidoc.Selection.GetElementIds();
            Document doc = uidoc.Document;
            foreach (ElementId elemId in ids)
            {
                Element elem = doc.GetElement(elemId);
                if (elem != null && elem.Category != null &&
                    (elem.Category.Name == "Structural Columns" || elem.Category.Name == "Structural Framing"))
                {
                    elements.Insert(elem);
                }
            }
            return Result.Failed;
        }
    }
}
