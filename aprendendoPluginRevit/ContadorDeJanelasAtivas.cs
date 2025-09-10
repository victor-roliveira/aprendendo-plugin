using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class ContadorDeJanelasAtivas : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;

            // Cria um filtro para janelas
            FilteredElementCollector windowsCollector = new FilteredElementCollector(doc, doc.ActiveView.Id)
                .OfCategory(BuiltInCategory.OST_Windows)
                .WhereElementIsNotElementType();

            ICollection<ElementId> windows = windowsCollector.ToElementIds();

            string info = $"Número de janelas na vista ativa: {windows.Count}\n\n";

            foreach (var windowId in windows)
            {
                Element window = doc.GetElement(windowId);
                info += $"ID: {window.Id.Value}, Nome: {window.Name}\n";
            }

            TaskDialog.Show("Contador de Janelas na Vista Ativa", info);
            return Result.Succeeded;
        }
    }
}
