namespace Proyecto_Papelería_Mundo.ViewModel
{
	public class UsuarioVM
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
	}
}
