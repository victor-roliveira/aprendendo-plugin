using aprendendoPluginRevit.views;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class ComandoRenomeadorInterativo : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            // 1. Pega as portas selecionadas pelo usuário (Aula 2)
            ICollection<ElementId> idsSelecionados = uidoc.Selection.GetElementIds();
            if (idsSelecionados.Count == 0)
            {
                TaskDialog.Show("Aviso", "Por favor, selecione algumas portas primeiro.");
                return Result.Cancelled;
            }

            // 2. CRIA E MOSTRA NOSSA JANELA WPF
            JanelaRenomeador janela = new JanelaRenomeador();
            bool? resultado = janela.ShowDialog(); // ShowDialog pausa o código até a janela ser fechada

            // 3. VERIFICA O RESULTADO DA JANELA
            // O código só continua se o usuário clicou em "OK"
            if (resultado == true)
            {
                // 4. PEGA OS VALORES DA JANELA
                string prefixo = janela.Prefixo;
                int numero = janela.NumeroInicial;

                // 5. EXECUTA A LÓGICA DE MODIFICAÇÃO (Aula 3)
                using (Transaction t = new Transaction(doc, "Renomear Marcas das Portas"))
                {
                    t.Start();

                    foreach (ElementId id in idsSelecionados)
                    {
                        Element porta = doc.GetElement(id);
                        if (porta.Category.Id.Value == (int)BuiltInCategory.OST_Doors)
                        {
                            Parameter paramMarca = porta.get_Parameter(BuiltInParameter.ALL_MODEL_MARK);
                            if (paramMarca != null && !paramMarca.IsReadOnly)
                            {
                                paramMarca.Set(prefixo + numero.ToString());
                                numero++;
                            }
                        }
                    }

                    t.Commit();
                }
                TaskDialog.Show("Sucesso", $"{idsSelecionados.Count} portas foram processadas.");
            }

            return Result.Succeeded;
        }
    }
}
