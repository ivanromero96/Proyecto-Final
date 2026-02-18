namespace Proyecto_Papelería_Mundo.Models
{
	public class Tipo_Pago
	{
		public int Id_Tipo_Pago { get; set; }
		public string Nombre { get; set; }

		public virtual ICollection<Registro_Venta> Registro_VentaTP { get; set; } = new List<Registro_Venta>();

	}
}
