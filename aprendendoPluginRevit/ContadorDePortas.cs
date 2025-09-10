using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class ContadorDePortas : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Document doc = commandData.Application.ActiveUIDocument.Document;

            // Cria um filtro para portas
            FilteredElementCollector doorsCollector = new FilteredElementCollector(doc)
                .OfCategory(BuiltInCategory.OST_Doors)
                .WhereElementIsNotElementType();

            ICollection<ElementId> doors = doorsCollector.ToElementIds();

            int numberOfDoors = doors.Count;

            TaskDialog.Show("Contador de Portas", $"Número total de portas no projeto: {numberOfDoors}");

            return Result.Succeeded;
        }
    }
}
