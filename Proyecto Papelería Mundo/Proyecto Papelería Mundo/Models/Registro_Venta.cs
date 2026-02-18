namespace Proyecto_Papelería_Mundo.Models
{
	public class Registro_Venta
	{
		public int Id_Registro { get; set; }
		public DateTime Fecha { get; set; }
		public int Valor_Venta { get; set; }
		public int Cliente_Id { get; set; }
		public int? Usuario_Id { get; set; }
		public int Tipo_Pago_Id { get; set; }

		public virtual usuario? UsuarioRV { get; set; }
		public virtual clientes? ClientesRV { get; set; }
		public virtual Tipo_Pago ? Tipo_PagoRV { get; set; }

        public virtual ICollection<detalle_registro_venta> DetalleRegistro_VentaRV { get; set; } = new List<detalle_registro_venta>();


    }
}
