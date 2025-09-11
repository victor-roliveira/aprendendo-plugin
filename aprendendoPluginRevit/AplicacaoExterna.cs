using System.Reflection;
using Autodesk.Revit.UI;

namespace aprendendoPluginRevit
{
    public class AplicacaoExterna : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            //1. Cria uma nova aba no painel (Ribbon)
            string nomeAba = "Minhas Ferramentas";
            application.CreateRibbonTab(nomeAba);

            //2. Cria um novo painel dentro da aba 
            RibbonPanel meuPainel = application.CreateRibbonPanel(nomeAba, "Modificar Altura");

            //3. Cria um botão dentro do painel
            string caminhoDll = Assembly.GetExecutingAssembly().Location;

            //Definições do botão
            PushButtonData botaoModificadorAltura = new PushButtonData("btnModificadorAltura", // Nome interna do botão
                "Modificador de Altura", // Texto que aparece no botão
                caminhoDll, // Caminho da DLL que contém o comando
                "aprendendoPluginRevit.ModificarAlturaPorta.cs" // Classe que implementa o comando
            );

            //Adiciona o botão ao painel
            PushButton botao = meuPainel.AddItem(botaoModificadorAltura) as PushButton;

            return Result.Succeeded;
        }
        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
