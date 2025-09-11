using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class RenomearMarcasDePortas : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            FilteredElementCollector collector = new FilteredElementCollector(doc);

            IList<Element> portas = collector.OfCategory(BuiltInCategory.OST_Doors)
                                             .WhereElementIsNotElementType()
                                             .ToElements();

            if (portas.Count == 0)
            {
                TaskDialog.Show("Renomear Marcas de Portas", "Nenhuma porta encontrada no modelo.");
                return Result.Succeeded;
            }

            try
            {
                using (Transaction t = new Transaction(doc, "Renomear Marcas de Portas"))
                {
                    t.Start();
                    int contador = 1;

                    foreach (Element porta in portas)
                    {
                        Parameter parametroMarca = porta.get_Parameter(BuiltInParameter.ALL_MODEL_MARK);

                        if (parametroMarca != null && !parametroMarca.IsReadOnly)
                        {
                            string novaMarca = "PORTA-" + contador.ToString("D2");
                            parametroMarca.Set(novaMarca);
                        }

                        contador++;
                    }

                    t.Commit();
                }

                TaskDialog.Show("Portas renomeadas", $"{portas.Count} foram renomeadas com sucesso!");
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }

            return Result.Succeeded;
        }
    }
}
