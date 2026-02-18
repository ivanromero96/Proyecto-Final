using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using System.Globalization;

namespace Proyecto_Papelería_Mundo.Controllers
{
	[Authorize]
	public class ListaCompraController : Controller
    {
        private readonly PMDBContext _context;
        
        //Constructor, inyeccion de dependencias
        public ListaCompraController(PMDBContext pMDBContext)
        {
            _context = pMDBContext;
        }

        // GET: Ver la lista de compra
        public async Task<IActionResult> Index( string buscar)
        {
            List<ListaCompra> listaCompras = await _context.ListaDBC.Include(o => o.ProductosLC).ToListAsync();
			int sum = listaCompras.Sum(x => x.precio_cantidad);
			ViewData["Mensaje"] = sum.ToString("C", new CultureInfo("es-CO"));

			if (!string.IsNullOrEmpty(buscar))
			{
				listaCompras = await _context.ListaDBC.Include(o => o.ProductosLC).Where(c => c.ProductosLC.nombre.Contains(buscar) || c.ProductosLC.referencia.Contains(buscar)).ToListAsync();
				
			}
			return View(listaCompras);
        }

        // GET: Listar los productos disponibles
        public async Task<IActionResult> ListaProductos(string buscar)
        {
            List<productos> list = await _context.producto.ToListAsync();
			if (!string.IsNullOrEmpty(buscar))
			{
				list = await _context.producto.Where(c => c.nombre.Contains(buscar) || c.referencia.Contains(buscar)).ToListAsync();
			}
			return View(list);
        }

        // GET: Agregar un producto a la lista de compra 
        public async Task<IActionResult> Create(int id)
        {
            return View();
        }

        // POST: Agregar un producto a la lista de compra 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int id, ListaCompra listaCompras)
        {
            try
            {
                var lC = await _context.ListaDBC.FirstOrDefaultAsync(m => m.productos_id == id);
                if(lC is null) {
                    int result;
                    productos producto = await _context.producto.FirstAsync(x => x.id == id);
                    if (listaCompras.cantidad_solicitada > producto.cantidad_disponible)
                    {
                        result = producto.cantidad_disponible;
                    }
                    else { result = listaCompras.cantidad_solicitada; }
                    ListaCompra listacompra = new ListaCompra()
                    {
                        precio = producto.precio,
                        cantidad_solicitada = result,
                        productos_id = producto.id,
                        precio_cantidad = result * producto.precio,
                    };
                    await _context.ListaDBC.AddAsync(listacompra);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "ListaCompra");
                }
                else {
                    int cantR;
                    int cantT;
                    var productol = await _context.ListaDBC.FirstOrDefaultAsync(m => m.id == lC.id);
                    productos producto = await _context.producto.FirstAsync(x => x.id == id);

                    cantR = productol.cantidad_solicitada + listaCompras.cantidad_solicitada;
                    if (cantR > producto.cantidad_disponible)
                    {
                        cantT = producto.cantidad_disponible;
                    }
                    else { cantT=cantR; }


                    productol.cantidad_solicitada = cantT;
                    productol.precio_cantidad = cantT * productol.precio;

                    _context.ListaDBC.Update(productol);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("Index", "ListaCompra");
                }
                
            }
            catch
            {
                return View();
            }
        }

        // GET: Editar ítem de la lista de compra
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) { return NotFound(); }

            var lC = await _context.ListaDBC
                .FirstOrDefaultAsync(m => m.id == id);
            if (lC == null)
            { return NotFound(); }
            return View(lC);
        }

        // POST: Editar ítem de la lista de compra
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ListaCompra listaCompra)
        {
            try
            {
                /* var producto = await _context.ListaDBC
                 .FirstOrDefaultAsync(m => m.id == id);
                 producto.cantidad_solicitada = listaCompra.cantidad_solicitada;
                 producto.precio_cantidad = listaCompra.cantidad_solicitada * producto.precio;*/
                int cantR;
                int cantT;
                var productol = await _context.ListaDBC.FirstOrDefaultAsync(m => m.id == id);
                productos producto = await _context.producto.FirstAsync(x => x.id == productol.productos_id);

                if (listaCompra.cantidad_solicitada > producto.cantidad_disponible)
                {
                    cantT = producto.cantidad_disponible;
                }
                else { cantT = listaCompra.cantidad_solicitada; }


                productol.cantidad_solicitada = cantT;
                productol.precio_cantidad = cantT * productol.precio;

                _context.ListaDBC.Update(productol);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "ListaCompra");
            }
            catch
            {
                return View();
            }
        }

        // GET: Eliminar producto de la lista
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null) { return NotFound(); }
            var lC = await _context.ListaDBC.Include(o => o.ProductosLC)
                .FirstOrDefaultAsync(m => m.id == id);
            if (lC == null)
            { return NotFound(); }
            return View(lC);
        }

        // POST: Eliminar producto de la lista
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id ,ListaCompra lista)
        {
            try
            {
                if (id == null) { return NotFound(); }
                var producto = await _context.ListaDBC
                    .FirstOrDefaultAsync(m => m.id == id);
                if (producto == null)
                {
                    return NotFound();
                }

                _context.ListaDBC.Remove(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "ListaCompra");
            }
            catch
            {
                return View();
            }
        }
    }
}
