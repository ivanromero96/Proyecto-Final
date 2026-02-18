using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Papelería_Mundo.Models
{
	
	public class rol_usuario
	{
		public int id_rol { get; set; }
		public string Nombre_rol { get; set; }
		public virtual ICollection<usuario> Usuariosu { get; set; } = new List<usuario>();
	}
}
