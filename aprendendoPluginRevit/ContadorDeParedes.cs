using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class ContadorDeParedes : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            ICollection<ElementId> elementIds = uidoc.Selection.GetElementIds();

            if (elementIds.Count == 0)
            {
                TaskDialog.Show("Contador de Paredes", "Nenhum elemento selecionado.");
                return Result.Succeeded;
            }

            List<Element> walls = new List<Element>();

            foreach (ElementId id in elementIds)
            {
                Element element = doc.GetElement(id);
                if (element.Category != null && element.Category.Id.Value == (int)BuiltInCategory.OST_Walls)
                {
                    walls.Add(element);
                }
            }

            if (walls.Count == 0)
            {
                TaskDialog.Show("Contador de Paredes", "Nenhuma parede selecionada.");
                return Result.Succeeded;
            }

            string info = $"Número de paredes selecionadas: {walls.Count}\n\n"; 
            foreach (Element wall in walls)
            {
                info += $"ID: {wall.Id.Value}, Nome: {wall.Name}\n";
            }

            TaskDialog.Show("Contador de Paredes", info);
            return Result.Succeeded;
        }
    }
}
