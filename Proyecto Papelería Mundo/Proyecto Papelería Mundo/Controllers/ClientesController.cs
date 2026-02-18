
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using System.Globalization;

namespace Proyecto_Papelería_Mundo.Controllers
{
	[Authorize]
	public class ClientesController : Controller
	{
		private readonly PMDBContext _context;

		//Constructor
		public ClientesController(PMDBContext pMDBContext)
		{
			_context = pMDBContext;
		}
		
		// GET:  Listar clientes
		public async Task<IActionResult> Index( string buscar)
		{
			List<clientes> listac = await _context.cliente.ToListAsync();
			if (!string.IsNullOrEmpty(buscar))
			{
				listac = await _context.cliente.Where(c => c.nombres.Contains(buscar)).ToListAsync();
			}
			return View(listac);
		}

		// GET: Detalles del cliente
		public async Task<IActionResult> Details(int id)
		{
			var a = await _context.cliente.FirstOrDefaultAsync(m => m.id_clientes == id);
			var vm = new ClientesVM()
			{
				id_clientes = a.id_clientes,
				nombres = a.nombres,
				número_documento = a.número_documento,
				apellidos = a.apellidos,
				teléfono = a.teléfono,
				correo = a.correo,
				dirección = a.dirección,
			};
			return View(vm);
		}

		// GET: Agregar cliente
		public ActionResult Create()
		{
			return View();
		}

		// POST: Agregar cliente
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(ClientesVM clientesVM)
		{
			try
			{
                //12-02-2026
                var clienteExistente = await _context.cliente.IgnoreQueryFilters()
					.FirstOrDefaultAsync(c => c.número_documento == clientesVM.número_documento);

                if (clienteExistente != null)
                {
                    if (!clienteExistente.activo)
                    {
						clienteExistente.teléfono = clientesVM.teléfono;
						clienteExistente.correo = clientesVM.correo;
						clienteExistente.dirección = clientesVM.dirección;
                        clienteExistente.activo = true;
                        await _context.SaveChangesAsync();
                        return RedirectToAction("Index", "Clientes");
                    }
                    ViewData["Mensaje4"] = "El cliente ya está registrado.";
                    ModelState.AddModelError("", "El cliente ya está registrado.");
                    return View();
                }
                //
                clientes cliente = new clientes();
				{
					cliente.número_documento = clientesVM.número_documento;
					cliente.nombres = clientesVM.nombres;
					cliente.apellidos = clientesVM.apellidos;
					cliente.teléfono = clientesVM.teléfono;
					cliente.dirección = clientesVM.dirección;
					cliente.correo = clientesVM.correo;
					cliente.activo = true;
				}
				await _context.cliente.AddAsync(cliente);
				await _context.SaveChangesAsync();
				return RedirectToAction("Index", "Clientes");
			}
			catch
			{
				return View();
			}
		}

        public ActionResult CreateRolCajero()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>CreateRolCajero(ClientesVM clientesVM)
        {
            try
            {
                clientes cliente = new clientes();
                {
                    cliente.número_documento = clientesVM.número_documento;
                    cliente.nombres = clientesVM.nombres;
                    cliente.apellidos = clientesVM.apellidos;
                    cliente.teléfono = clientesVM.teléfono;
                    cliente.dirección = clientesVM.dirección;
                    cliente.correo = clientesVM.correo;
                }
                await _context.cliente.AddAsync(cliente);
                await _context.SaveChangesAsync();
                return RedirectToAction("IndexCajero", "Home");
            }
            catch
            {
                return View();
            }
        }

        // GET: Editar cliente
        public async Task<IActionResult> Edit(int id)
		{
			if (id == null) { return NotFound(); }

			var cliente = await _context.cliente
				.FirstOrDefaultAsync(m => m.id_clientes == id);
			if (cliente == null)
			{ return NotFound(); }
			var pvm = new ClientesVM()
			{
				número_documento = cliente.número_documento,
				nombres = cliente.nombres,
				apellidos = cliente.apellidos,
				teléfono = cliente.teléfono,
				dirección = cliente.dirección,
				correo = cliente.correo,
			};
			return View(pvm);
		}

		// POST: Editar cliente
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(int id, ClientesVM vM)
		{
			try
			{
				var cliente = await _context.cliente
				.FirstOrDefaultAsync(m => m.id_clientes == id);
				if (cliente == null) { return NotFound(); }
				cliente.número_documento = vM.número_documento;
				cliente.nombres = vM.nombres;
				cliente.apellidos = vM.apellidos;
				cliente.teléfono = vM.teléfono;
				cliente.dirección = vM.dirección;
				cliente.correo = vM.correo;

				_context.cliente.Update(cliente);
				await _context.SaveChangesAsync();
				return RedirectToAction("Index", "Clientes");
			}
			catch
			{
				return View();
			}
		}

		// GET: Eliminar Cliente
		public async Task<IActionResult> Delete(int id)
		{
			if (id == null) { return NotFound(); }
			var producto = await _context.cliente
				.FirstOrDefaultAsync(m => m.id_clientes == id);
			if (producto == null)
			{
				return NotFound();
			}
			return View(producto);
		}

		// POST: Eliminar cliente
		[HttpPost]
		public async Task<IActionResult> Delete(int id, clientes clientes1)
		{
			try
			{
                if (id == null) { return NotFound(); }
                var producto = await _context.cliente
                    .FirstOrDefaultAsync(m => m.id_clientes == id);
                if (producto == null)
                {
                    return NotFound();
                }
				producto.activo = false;//mod 
                // _context.Remove(producto);
                await _context.SaveChangesAsync();
				return RedirectToAction("Index", "Clientes");
			}
			catch
			{
				return View();
			}
		}
	}
}
