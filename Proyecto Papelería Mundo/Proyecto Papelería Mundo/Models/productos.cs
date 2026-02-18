namespace Proyecto_Papelería_Mundo.Models
{
    public class productos
    {
        public int id { get; set; }
        public string referencia { get; set; }
        public string nombre { get; set; }
        public int precio { get; set; }
        public int cantidad_disponible { get; set; }
        public bool activo { get; set; }  //mod 300126

        public virtual ICollection<ListaCompra> LC { get; set; } =new List<ListaCompra>();
        public virtual ICollection<detalle_registro_venta> DetalleRegistroVentaPro { get; set; } = new List<detalle_registro_venta>();

    }
}
