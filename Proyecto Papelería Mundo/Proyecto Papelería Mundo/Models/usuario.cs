using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Papelería_Mundo.Models
{
	
	public class usuario
	{
		
		public int id_usuario { get; set; }
		public int número_documento { get; set; }
		public string nombres { get; set; }
		public string apellidos { get; set; }
		public string teléfono { get; set; }
		public string dirección { get; set; }
		public string correo { get; set; }
		public string contraseña { get; set; }
		public int rol_id { get; set; }
        public bool activo { get; set; }    //mod 210126
        public virtual rol_usuario? rol { get; set; }

		public virtual ICollection<Registro_Venta> Registro_VentaU { get; set; } = new List<Registro_Venta>();

	}
}
