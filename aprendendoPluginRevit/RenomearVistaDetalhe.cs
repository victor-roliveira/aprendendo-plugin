using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class RenomearVistaDetalhe : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            FilteredElementCollector collector = new FilteredElementCollector(doc);
            IList<Element> vistas = collector.OfClass(typeof(View)).ToElements();

            int vistasRenomeadas = 0;

            try
            {
                using (Transaction t = new Transaction(doc, "Renomear Vistas de Detalhe"))
                {
                    t.Start();
                    foreach (Element ele in vistas)
                    {
                        View vista = ele as View;

                        if (vista == null) continue;

                        if (vista.ViewType == ViewType.Detail && !vista.Pinned)
                        {
                            Parameter paramNome = vista.get_Parameter(BuiltInParameter.VIEW_NAME);

                            if (paramNome != null && !paramNome.IsReadOnly)
                            {
                                string nomeAtual = paramNome.AsString();
                                string novoNome = nomeAtual.ToUpper();

                                if (nomeAtual != novoNome)
                                {
                                    paramNome.Set(novoNome);
                                    vistasRenomeadas++;
                                }
                            }
                        }
                    }

                    t.Commit();
                }
                TaskDialog.Show("Renomear Vistas de Detalhe", $"{vistasRenomeadas} vistas de detalhe foram renomeadas.");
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
