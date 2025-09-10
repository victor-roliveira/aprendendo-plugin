using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace aprendendoPluginRevit
{
    [Transaction(TransactionMode.Manual)]
    public class ModificarAlturaPorta : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                ISelectionFilter filtroPorta = new DoorSelectionFilter();
                Reference referencia = uidoc.Selection.PickObject(ObjectType.Element, filtroPorta, "Por favor, selecione uma porta");
                Element portaSelecionada = doc.GetElement(referencia);

                ElementId tipoId = portaSelecionada.GetTypeId();
                ElementType tipoDaPorta = doc.GetElement(tipoId) as ElementType;

                double novaAlturaMetros = 2.5;

                double novaAlturaPes = UnitUtils.ConvertToInternalUnits(novaAlturaMetros, UnitTypeId.Meters);

                using (Transaction t = new Transaction(doc, "Alterar Altura do Tipo de Porta"))
                {
                    t.Start();

                    Parameter paramAltura = tipoDaPorta.get_Parameter(BuiltInParameter.DOOR_HEIGHT);

                    if (paramAltura != null && !paramAltura.IsReadOnly)
                    {
                        paramAltura.Set(novaAlturaPes);
                    }
                    else
                    {
                        TaskDialog.Show("Erro", "Não foi possível encontrar ou modificar o parâmetro de altura.");
                        t.RollBack(); 
                        return Result.Failed;
                    }

                    t.Commit();
                }

                TaskDialog.Show("Sucesso", $"A altura do tipo de porta '{tipoDaPorta.Name}' foi alterada para {novaAlturaMetros}m.");
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }

            return Result.Succeeded;
        }
    }

    public class DoorSelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            if (elem.Category != null && elem.Category.Id.Value == (int)BuiltInCategory.OST_Doors)
            {
                return true;
            }
            return false;
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }
}