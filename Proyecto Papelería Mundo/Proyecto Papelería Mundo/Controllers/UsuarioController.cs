using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using System.Security.Claims;

namespace Proyecto_Papelería_Mundo.Controllers
{
	[Authorize]
	public class UsuarioController : Controller
	{
		private readonly PMDBContext _dbContext;
		////Constructor, inyección de dependencias
		public UsuarioController(PMDBContext pMDBContext)
		{
			_dbContext = pMDBContext;
		}
		// GET: Ver lista de usuarios
		public async Task<IActionResult> Index(string buscar)
		{
			List<usuario> lista = await _dbContext.usuariod.Include(o => o.rol).ToListAsync();
			if (!string.IsNullOrEmpty(buscar))
			{
				int numero = Convert.ToInt32(buscar);
				lista = await _dbContext.usuariod.Include(o => o.rol).Where(c => c.número_documento== numero ).ToListAsync();
			}
			return View(lista);

		}

		// GET: Ver detalles del usuario
		public async Task<IActionResult> Details(int id)
		{

			var a = await _dbContext.usuariod.Include(o => o.rol).FirstOrDefaultAsync(m => m.id_usuario == id);

			return View(a);
		}

		// GET: Formulario para crear usuario
		public ActionResult Create()
		{
			return View();
		}

		// POST: Crear usuario
		[HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> Create(UsuarioVM usuarioVM)
		{
			try
			{
                //12-02-2026
                var UsuarioExistente = await _dbContext.usuariod.IgnoreQueryFilters()
                    .FirstOrDefaultAsync(c => c.número_documento == usuarioVM.número_documento);

                if (UsuarioExistente != null)
                {
                    if (!UsuarioExistente.activo)
                    {
                        UsuarioExistente.teléfono = usuarioVM.teléfono;
                        UsuarioExistente.correo = usuarioVM.correo;
                        UsuarioExistente.dirección = usuarioVM.dirección;
                        UsuarioExistente.activo = true;
                        await _dbContext.SaveChangesAsync();
                        return RedirectToAction("Index", "Usuario");
                    }
                    ViewData["Mensaje5"] = "El usuario ya está registrado.";
                    ModelState.AddModelError("", "El Usuario ya está registrado.");
                    return View();
                }
                //
                usuario us = new usuario();
				{
					us.número_documento = usuarioVM.número_documento;
					us.nombres = usuarioVM.nombres;
					us.apellidos = usuarioVM.apellidos;
					us.teléfono = usuarioVM.teléfono;
					us.dirección = usuarioVM.dirección;
					us.correo = usuarioVM.correo;
					us.rol_id = usuarioVM.rol_id;
					us.contraseña = usuarioVM.contraseña;
                    us.activo = true;
                }
				await _dbContext.usuariod.AddAsync(us);
				await _dbContext.SaveChangesAsync();
				return RedirectToAction("Index", "Usuario");
			}
			catch
			{
				return View();
			}
		}

		// GET: Traer información del usuario y formulario para actualizar
		public async Task<IActionResult> Edit(int id)
		{
			if (id == null) { return NotFound(); }

			var usuario = await _dbContext.usuariod
				.FirstOrDefaultAsync(m => m.id_usuario == id);
			if (usuario == null)
			{ return NotFound(); }

			return View(usuario);
		}

		// POST: Editar Usuario
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, usuario vM)
		{
			try
			{
				var producto = await _dbContext.usuariod
				.FirstOrDefaultAsync(m => m.id_usuario == id);
				producto.número_documento = vM.número_documento;
				producto.nombres = vM.nombres;
				producto.apellidos = vM.apellidos;
				producto.teléfono = vM.teléfono;
				producto.correo = vM.correo;
				producto.dirección = vM.dirección;
				producto.rol_id = vM.rol_id;

				_dbContext.usuariod.Update(producto);
				await _dbContext.SaveChangesAsync();
				return RedirectToAction("Index", "Usuario");
			}
			catch
			{
				return View();
			}
		}

		// GET: Ver información de usuario que se eliminara
		public async Task<IActionResult> Delete(int id)
		{
			if (id == null) { return NotFound(); }
			var usuario = await _dbContext.usuariod.FirstOrDefaultAsync(m => m.id_usuario == id);
			if (usuario == null)
			{
				return NotFound();
			}
			return View(usuario);
		}

		// POST: Eliminar usuario
		[HttpPost]
		public async Task<IActionResult> Delete(int id, usuario usuario1)
		{
			try
			{
                if (id == null) { return NotFound(); }
                var producto = await _dbContext.usuariod
                    .FirstOrDefaultAsync(m => m.id_usuario == id);
                if (producto == null)
                {
                    return NotFound();
                }
                producto.activo = false;//mod 210126 
                //_dbContext.Remove(producto);
                await _dbContext.SaveChangesAsync();
				return RedirectToAction("Index", "Usuario");
			}
			catch
			{
				return View();
			}
		}


		// GET: Traer información del usuario y formulario para actualizar
		[HttpGet]
        public async Task<IActionResult> EditProfile()
        {

            var s = Convert.ToInt32 (User.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).SingleOrDefault());
            if (s == null) { return NotFound(); }

            var usuario = await _dbContext.usuariod
                .FirstOrDefaultAsync(m => m.id_usuario == s);
            if (usuario == null)
            { return NotFound(); }

            return View(usuario);
        }

        // POST: Editar Usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile( usuario vM)
        {
            try
            {
                var s = Convert.ToInt32(User.Claims.Where(c => c.Type == ClaimTypes.NameIdentifier).Select(c => c.Value).SingleOrDefault());
                if (s == null) { return NotFound(); }

                var producto = await _dbContext.usuariod
                    .FirstOrDefaultAsync(m => m.id_usuario == s);
              
                producto.número_documento = vM.número_documento;
                producto.nombres = vM.nombres;
                producto.apellidos = vM.apellidos;
                producto.teléfono = vM.teléfono;
                producto.correo = vM.correo;
                producto.dirección = vM.dirección;
                //producto.rol_id = vM.rol_id;

                _dbContext.usuariod.Update(producto);
                await _dbContext.SaveChangesAsync();

				//var teo = User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).SingleOrDefault();
				var teo = vM.rol_id;
                if (teo == 2) { return RedirectToAction("IndexCajero", "Home"); }
				return RedirectToAction("Index", "Home");
            }
            catch
            {
                return View();
            }
        }
    }
}
