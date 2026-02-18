namespace Proyecto_Papelería_Mundo.Models
{
    public class detalle_registro_venta
    {
        public int id_detalle { get; set; }
        public int valor_unidad_dia { get; set; }
        public int cantidad_vendida { get; set; }
        public int valor_cantidad { get; set; }
        public int productos_id { get; set; }
        public int registro_venta_id { get; set; }
        public virtual productos? ProductosDRV { get; set; }
        public virtual Registro_Venta? Registro_VentaDRV { get; set; }
    }
}
