using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.IO;
using MessageBox = System.Windows.Forms.MessageBox;

namespace TH_B9
{
    [Autodesk.Revit.Attributes.Transaction(Autodesk.Revit.Attributes.TransactionMode.Manual)]
    public class E005_PositionParameters : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            string[] paramNames = new string[]
            {
                "ElementID",
                "Position_X1",
                "Position_Y1",
                "Position_Z1",
                "Position_X2",
                "Position_Y2",
                "Position_Z2"
            };

            BuiltInCategory[] targetCategories = new BuiltInCategory[]
            {
                BuiltInCategory.OST_Walls,
                BuiltInCategory.OST_StructuralColumns,
                BuiltInCategory.OST_StructuralFraming,
                BuiltInCategory.OST_Floors,
                BuiltInCategory.OST_StructuralFoundation,
                BuiltInCategory.OST_Doors,
                BuiltInCategory.OST_Windows
            };

            // Bước 1: Tạo và gắn 7 Shared Instance Parameters cho các loại cấu kiện (Tường/Vách, Cột, Dầm, Sàn, Móng, Cửa)
            Transaction trans = new Transaction(doc);
            trans.Start("instance binding");

            string sharedParamPath = "E:\\học tập\\Bộ môn lt ứd trong xd\\LaptrinhBIM\\B9\\ShareParameter.txt";
            if (!File.Exists(sharedParamPath))
            {
                FileStream fileStream = File.Create(sharedParamPath);
                fileStream.Close();
            }

            doc.Application.SharedParametersFilename = sharedParamPath;
            DefinitionFile defFile = doc.Application.OpenSharedParameterFile();
            SetNewParameters(uidoc.Application, defFile, paramNames, targetCategories);
            trans.Commit();

            // Bước 2: Tự động gán dữ liệu ElementID và tọa độ cho TOÀN BỘ cấu kiện thuộc các loại trên trong mô hình
            ElementMulticategoryFilter multiFilter = new ElementMulticategoryFilter(new List<BuiltInCategory>(targetCategories));
            IList<Element> elemList = new FilteredElementCollector(doc)
                .WherePasses(multiFilter)
                .WhereElementIsNotElementType()
                .ToElements();

            Transaction trans2 = new Transaction(doc);
            trans2.Start("set values for parameters");
            int count = 0;
            foreach (Element elem in elemList)
            {
                if (elem != null)
                {
                    this.setPositionParameters(elem);
                    count++;
                }
            }
            trans2.Commit();

            MessageBox.Show("Đã tạo 7 parameter và gán dữ liệu thành công cho toàn bộ " + count + " đối tượng trong mô hình!");
            return Result.Succeeded;
        }

        public void SetNewParameters(UIApplication app, DefinitionFile myDefinitionFile, string[] paramNames, BuiltInCategory[] targetCategories)
        {
            DefinitionGroups myGroups = myDefinitionFile.Groups;
            DefinitionGroup myGroup = myGroups.get_Item("Revit API Course") ?? myGroups.Create("Revit API Course");

            CategorySet myCategories = app.Application.Create.NewCategorySet();
            Document doc = app.ActiveUIDocument.Document;
            foreach (BuiltInCategory bic in targetCategories)
            {
                Category cat = doc.Settings.Categories.get_Item(bic);
                if (cat != null && cat.AllowsBoundParameters)
                {
                    myCategories.Insert(cat);
                }
            }

            InstanceBinding instanceBinding = app.Application.Create.NewInstanceBinding(myCategories);
            BindingMap bindingMap = doc.ParameterBindings;

            foreach (string paramName in paramNames)
            {
                // Kiểm tra xem tham số cùng tên đã có sẵn trong BindingMap chưa
                Definition existingDef = null;
                DefinitionBindingMapIterator it = bindingMap.ForwardIterator();
                it.Reset();
                while (it.MoveNext())
                {
                    if (it.Key != null && it.Key.Name == paramName)
                    {
                        existingDef = it.Key;
                        break;
                    }
                }

                if (existingDef != null)
                {
                    bindingMap.ReInsert(existingDef, instanceBinding, GroupTypeId.Text);
                }
                else
                {
                    Definition myDefinition = myGroup.Definitions.get_Item(paramName);
                    if (myDefinition == null)
                    {
                        ExternalDefinitionCreationOptions option = new ExternalDefinitionCreationOptions(paramName, SpecTypeId.String.Text);
                        myDefinition = myGroup.Definitions.Create(option);
                    }
                    bindingMap.Insert(myDefinition, instanceBinding, GroupTypeId.Text);
                }
            }
        }

        public void setPositionParameters(Element elem)
        {
            setParam(elem, "ElementID", elem.Id.ToString());

            LocationPoint locationPoint = elem.Location as LocationPoint;
            if (locationPoint != null)
            {
                XYZ point = locationPoint.Point as XYZ;
                setParam(elem, "Position_X1", point.X.ToString());
                setParam(elem, "Position_Y1", point.Y.ToString());
                setParam(elem, "Position_Z1", point.Z.ToString());
                setParam(elem, "Position_X2", "");
                setParam(elem, "Position_Y2", "");
                setParam(elem, "Position_Z2", "");
                return;
            }

            LocationCurve locationCurve = elem.Location as LocationCurve;
            if (locationCurve != null)
            {
                Line locationLine = locationCurve.Curve as Line;
                if (locationLine != null)
                {
                    XYZ startPoint = locationLine.GetEndPoint(0);
                    XYZ endPoint = locationLine.GetEndPoint(1);
                    setParam(elem, "Position_X1", startPoint.X.ToString());
                    setParam(elem, "Position_Y1", startPoint.Y.ToString());
                    setParam(elem, "Position_Z1", startPoint.Z.ToString());
                    setParam(elem, "Position_X2", endPoint.X.ToString());
                    setParam(elem, "Position_Y2", endPoint.Y.ToString());
                    setParam(elem, "Position_Z2", endPoint.Z.ToString());
                    return;
                }
            }

            // Dự phòng cho Sàn (Floors), Móng, hoặc tường cong không có LocationPoint/Line
            BoundingBoxXYZ bbox = elem.get_BoundingBox(null);
            if (bbox != null)
            {
                setParam(elem, "Position_X1", bbox.Min.X.ToString());
                setParam(elem, "Position_Y1", bbox.Min.Y.ToString());
                setParam(elem, "Position_Z1", bbox.Min.Z.ToString());
                setParam(elem, "Position_X2", bbox.Max.X.ToString());
                setParam(elem, "Position_Y2", bbox.Max.Y.ToString());
                setParam(elem, "Position_Z2", bbox.Max.Z.ToString());
            }
        }

        private void setParam(Element ele, string paramName, string value)
        {
            foreach (Parameter para in ele.Parameters)
            {
                if (para.Definition.Name == paramName)
                {
                    try
                    {
                        para.Set(value);
                    }
                    catch (Exception ex) { }
                }
            }
        }
    }
}
