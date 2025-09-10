using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class PrimeiroComandoRevit : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            TaskDialog.Show("Primeiro Comando", "Olá, Revit!");

            return Result.Succeeded;
        }
    }
}
