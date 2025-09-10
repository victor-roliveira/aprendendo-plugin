using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class AprendendoDocUIDoc : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            ICollection<ElementId> elementsIds = uidoc.Selection.GetElementIds();

            if (elementsIds.Count == 0)
            {
                TaskDialog.Show("AprendendoDocUIDoc", "Nenhum elemento selecionado.");
                return Result.Succeeded;
            }

            string info = $"Número de elementos selecionados: {elementsIds.Count}\n\n";

            foreach (ElementId id in elementsIds)
            {
                Element element = doc.GetElement(id);
                info += $"ID: {id.Value}\n, Categoria: {element.Category},Nome: {element.Name}\n";
            }
            TaskDialog.Show("AprendendoDocUIDoc", info);

            return Result.Succeeded;
        }
    }
}
