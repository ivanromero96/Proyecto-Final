using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims; //se agregan esta para el login


namespace Proyecto_Papelerí­a_Mundo.Controllers
{
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;
        private readonly PMDBContext _dbContext;

        //Constructor
        public HomeController(ILogger<HomeController> logger, PMDBContext context)
        {
            _logger = logger;
            _dbContext = context;
        }
        //Inicio
        [Authorize]
        public async Task<IActionResult> Index()
        {

            return View();
        }

        public async Task<IActionResult> MapaNavegacion() 
        {
            return View();
        
        }
        public async Task<IActionResult> Manualdeusuario()
        {
            return View();

        }

        public async Task<IActionResult> Políticadeprivacidadytratamientodedatospersonales()
        {
            return View();

        }

        //Inicio Cajero
        [Authorize]
        public async Task<IActionResult> IndexCajero()
        {

            return View();
        }

        //GET: login 
        [HttpGet]
        public async Task<IActionResult> Login()
        {
            if (User.Identity!.IsAuthenticated)
            {
                var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
                string roleValue = roleClaim.Value;
                if (roleValue == "Cajero") {
                    return RedirectToAction("IndexCajero", "Home");
                }
                return RedirectToAction("Index", "Home");
            }//ultimo- si el usuario no cerro sesion antes de salir
            ViewData["Guia"] = "usuario:oscarbanban2009@hotmail.com , Contraseña:123456 ";
            return View();
        }

        //Post Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM vM)
        {
            usuario? user = await _dbContext.usuariod.Include(o => o.rol).Where(o => o.correo == vM.usuario && o.contraseña == vM.Contraseña).FirstOrDefaultAsync();
            if (user == null)
            {
                ViewData["Mensaje"] = "Datos incorrectos";
                return View();
            }
            //claims
            List<Claim> claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name,user.nombres),
                new Claim(ClaimTypes.Email,user.correo),
                new Claim(ClaimTypes.Role,user.rol.Nombre_rol),
                new Claim(ClaimTypes.Sid,user.número_documento.ToString()),
                new Claim(ClaimTypes.NameIdentifier,user.id_usuario.ToString())


            };
            ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            AuthenticationProperties properties = new AuthenticationProperties()
            {
                AllowRefresh = true,
            };
            await HttpContext.SignInAsync(
                   CookieAuthenticationDefaults.AuthenticationScheme,
              new ClaimsPrincipal(claimsIdentity),
                   properties
                );//

            if (user.rol.Nombre_rol == "Cajero") { return RedirectToAction("IndexCajero", "Home"); }
            return RedirectToAction("Index", "Home");


        }

        //Salir de la aplicacion
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Home");
        }
    }
}
