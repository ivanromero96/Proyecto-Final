using Proyecto_Papelería_Mundo.ViewModel;

namespace ProyectoPapeleriaMundo.QuestPDF
{
    public interface IPDFservice
    {
        byte[] GenerarPdf(DetallesRVViewModel detallesRVViewModel);
    }
}
