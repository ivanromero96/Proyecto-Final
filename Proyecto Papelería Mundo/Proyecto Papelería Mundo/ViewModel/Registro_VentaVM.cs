namespace Proyecto_Papelería_Mundo.ViewModel
{
	public class Registro_VentaVM
	{
		public int Id_Registro { get; set; }
		public DateTime Fecha { get; set; }
		public int Valor_Venta { get; set; }
		public int Cliente_Id { get; set; }
		public int Usuario_Id { get; set; }
		public int Tipo_Pago_Id { get; set; }
	}
}
