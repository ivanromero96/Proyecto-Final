namespace Proyecto_Papelería_Mundo.Models
{
	public class ListaCompra
	{
		public int id {  get; set; }	
		public int cantidad_solicitada { get; set; }
		public int precio_cantidad { get; set; }
		public int precio { get; set; }
		public int productos_id { get; set; }
		public virtual productos? ProductosLC { get; set; }
	}
}
