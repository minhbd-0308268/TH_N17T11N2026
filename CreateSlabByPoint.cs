using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System.Collections.Generic;
using System.Linq;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class CreateSlabByPoint : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;
            Transaction tx = new Transaction(doc);
            tx.Start("Create Sloped Slab");

            XYZ point1 = uidoc.Selection.PickPoint();
            XYZ point2 = uidoc.Selection.PickPoint();
            XYZ point3 = uidoc.Selection.PickPoint();
            XYZ point4 = uidoc.Selection.PickPoint();

            Line line1 = Line.CreateBound(point1, point2);
            Line line2 = Line.CreateBound(point2, point3);
            Line line3 = Line.CreateBound(point3, point4);
            Line line4 = Line.CreateBound(point4, point1);

            CurveLoop curveLoop = new CurveLoop();
            curveLoop.Append(line1);
            curveLoop.Append(line2);
            curveLoop.Append(line3);
            curveLoop.Append(line4);
            IList<CurveLoop> curveLoops = new List<CurveLoop> { curveLoop };

            Level level = new FilteredElementCollector(doc).OfClass(typeof(Level)).Where<Element>(e => e.Name.Equals("2F")).FirstOrDefault<Element>() as Level
                ?? new FilteredElementCollector(doc).OfClass(typeof(Level)).FirstElement() as Level;
            ElementId floorTypeId = Floor.GetDefaultFloorType(doc, false);
            Floor floor = Floor.Create(doc, curveLoops, floorTypeId, level.Id, true, line2, 0);
            tx.Commit();
            return Result.Succeeded;
        }
    }
}
