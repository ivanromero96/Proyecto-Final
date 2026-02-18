using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Proyecto_Papelería_Mundo.Models
{
    public class clientes
        {
        public int id_clientes { get; set; }
        public int número_documento { get; set; }
        public string nombres { get; set; }
        public string apellidos { get; set; }  
        public string teléfono { get; set; }  
        public string dirección { get; set; }  
        public string correo { get; set; }
        public bool activo { get; set; }    //mod

		public virtual ICollection<Registro_Venta> Registro_VentaC { get; set; } = new List<Registro_Venta>();

	}
}
