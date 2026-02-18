using Proyecto_Papelería_Mundo.Models;

namespace Proyecto_Papelería_Mundo.ViewModel
{
    public class DetallesRVViewModel
    {
        public int Id_Registro { get; set; }
        public DateTime Fecha { get; set; }
        public int Valor_Venta { get; set; }
        public string Cliente{ get; set; }
        public string Usuario { get; set; }
        public string Tipo_Pago { get; set; }
        public List<detalle_registro_venta> ListaItems { get; set; }
    }
}
