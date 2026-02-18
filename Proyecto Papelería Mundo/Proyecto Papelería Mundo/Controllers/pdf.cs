using Microsoft.AspNetCore.Mvc;
using Proyecto_Papelería_Mundo.ViewModel;

namespace ProyectoPapeleriaMundo.Controllers
{
    public class pdf : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

       
    }
}
