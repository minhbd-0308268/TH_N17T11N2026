using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Architecture;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class F006_Room : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Selection selElement = uidoc.Selection;
            Document doc = uidoc.Document;
            foreach (ElementId eleId in selElement.GetElementIds())
            {
                Element ele = doc.GetElement(eleId);
                XYZ origin = GetElementCenter(ele);
                if (origin == null) continue;
                Room room = GetRoomOfGroup(doc, origin);
                if (room != null)
                    MessageBox.Show("Đối tượng bạn đã lựa chọn trong Room:" + room.Name);
                else
                    MessageBox.Show("Đối tượng bạn đã lựa chọn không nằm trong Room nào!");
            }
            return Result.Succeeded;
        }

        public XYZ GetElementCenter(Element elem)
        {
            BoundingBoxXYZ bounding = elem.get_BoundingBox(null);
            if (bounding == null) return null;
            XYZ center = (bounding.Max + bounding.Min) * 0.5;
            MessageBox.Show(center.ToString());
            return center;
        }

        public Room GetRoomOfGroup(Document doc, XYZ point)
        {
            FilteredElementCollector collector = new FilteredElementCollector(doc);
            collector.OfCategory(BuiltInCategory.OST_Rooms);
            Room foundRoom = null;
            foreach (Element elem in collector)
            {
                Room room = elem as Room;
                if (room != null)
                {
                    if (room.IsPointInRoom(point))
                    {
                        foundRoom = room;
                        break;
                    }
                }
            }
            return foundRoom;
        }
    }
}
