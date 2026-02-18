using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using ProyectoPapeleriaMundo.QuestPDF;
using System.Security.Claims;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Proyecto_Papelería_Mundo.Controllers
{
    [Authorize]
    public class RegistrosVentasController : Controller
    {
        private readonly PMDBContext _dbContext;
        public RegistrosVentasController(PMDBContext pMDBContext, IPDFservice pDFservice) //pdf
        {

            _dbContext = pMDBContext;
            _pdfservice = pDFservice; //pdf
        }

        //pdf
        private readonly IPDFservice _pdfservice;////
       

        // GET: Listar Registros 
        public async Task<IActionResult> Index()
        {
            List<Registro_Venta> lista = await _dbContext.Registro_VentaDBC.
                Include(o => o.Tipo_PagoRV).
                Include(o => o.ClientesRV).IgnoreQueryFilters().//mod
                Include(o => o.UsuarioRV).IgnoreQueryFilters(). //mod210126
                ToListAsync();

            return View(lista);
        }

        // GET: Registar venta
        public async Task<IActionResult> Create()
        {
            List<ListaCompra> listaCompras = await _dbContext.ListaDBC.Include(o => o.ProductosLC).ToListAsync();
            int sum = listaCompras.Sum(x => x.precio_cantidad);
            ViewData["Mensaje"] = "$" + sum;

            return View();
        }

        //Realizar la suma para el valor total de la compra
        public int Suma()
        {
            List<ListaCompra> listaCompras = _dbContext.ListaDBC.Include(o => o.ProductosLC).ToList();
            int sum = listaCompras.Sum(x => x.precio_cantidad);
            ViewData["Mensaje"] = "$" + sum;

            return sum;
        }

        // POST: Registrar ventas
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Registro_VentaVM registrovm)
        {
            try
            {
                var sum = Suma();
                var usuario = await _dbContext.usuariod.FirstOrDefaultAsync(m => m.número_documento == registrovm.Usuario_Id);
                //
                var cliente = await _dbContext.cliente.FirstOrDefaultAsync(m => m.número_documento == registrovm.Cliente_Id);
                if (cliente == null)
                {
                    ViewData["Mensaje2"] = "Cliente no registrado, por favor registrese";
                    return View();
                }
                List<ListaCompra> listaCompras = await _dbContext.ListaDBC.Include(o => o.ProductosLC).ToListAsync();

                Registro_Venta us = new Registro_Venta();
                {
                    us.Tipo_Pago_Id = registrovm.Tipo_Pago_Id;
                    us.Usuario_Id = usuario.id_usuario;
                    us.Cliente_Id = cliente.id_clientes;
                    us.Fecha = DateTime.Now;
                    us.Valor_Venta = sum;
                }
                await _dbContext.Registro_VentaDBC.AddAsync(us);
                await _dbContext.SaveChangesAsync();
                //
                foreach (var item in listaCompras)
                {
                    var producto = await _dbContext.producto
                .FirstOrDefaultAsync(m => m.id == item.productos_id);
                    var cantt = producto.cantidad_disponible - item.cantidad_solicitada;
                    producto.cantidad_disponible = cantt;
                    _dbContext.producto.Update(producto);
                    await _dbContext.SaveChangesAsync();
                }
                var ultimoObjeto = _dbContext.Registro_VentaDBC.OrderByDescending(o => o.Id_Registro).FirstOrDefault(); // Reemplaza TuTabla y Id
                int idrv = ultimoObjeto.Id_Registro;
                foreach (var itemdrv in listaCompras)
                {
                    detalle_registro_venta drv = new detalle_registro_venta();
                    {
                        drv.valor_unidad_dia = itemdrv.precio;
                        drv.cantidad_vendida = itemdrv.cantidad_solicitada;
                        drv.valor_cantidad = itemdrv.precio_cantidad;
                        drv.productos_id= itemdrv.productos_id;
                        drv.registro_venta_id = idrv;
                    }
                    await _dbContext.Detalle_RegistroDBC.AddAsync(drv);
                    await _dbContext.SaveChangesAsync();
                }
                return RedirectToAction("DeleteAll", "RegistrosVentas");
            }
            catch
            {
                return View();
            }
        }


        // GET:  Ver registro a eliminar 
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null) { return NotFound(); }
            var registro = await _dbContext.Registro_VentaDBC.FirstOrDefaultAsync(m => m.Id_Registro == id);
            if (registro == null)
            {
                return NotFound();
            }
            return View(registro);
        }

        // POST: Eliminar registro
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, Registro_Venta registro1)
        {
            try
            {
                if (id == null) { return NotFound(); }

                var detalles = await _dbContext.Detalle_RegistroDBC.Where(d => d.registro_venta_id == id).ToListAsync();
                if (detalles == null){return NotFound();}
                if (detalles.Any()) {
                    _dbContext.Detalle_RegistroDBC.RemoveRange(detalles);
                    await _dbContext.SaveChangesAsync();
                }
                
                var producto = await _dbContext.Registro_VentaDBC
                    .FirstOrDefaultAsync(m => m.Id_Registro == id);
                if (producto == null){ return NotFound();}

                _dbContext.Remove(producto);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("Index", "RegistrosVentas");
            }
            catch{return View();}
        }


        //Eliminar toda la lista de compra
        public async Task<IActionResult> DeleteAll()
        {
            var entity = await _dbContext.ListaDBC.ToListAsync();
            _dbContext.RemoveRange(entity);
            await _dbContext.SaveChangesAsync();
            var roleClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
            string roleValue = roleClaim.Value;
            if (roleValue == "Cajero")
            {
                return RedirectToAction("IndexCajero", "Home");
            }
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Detail(int id ) {

            var a = await _dbContext.Registro_VentaDBC.Include(o => o.Tipo_PagoRV).
                Include(o => o.ClientesRV).IgnoreQueryFilters().
                Include(o => o.UsuarioRV).IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Id_Registro == id);

            List<detalle_registro_venta> lista = await _dbContext.Detalle_RegistroDBC.Include(o => o.Registro_VentaDRV).Include(o => o.ProductosDRV).IgnoreQueryFilters().Where(c => c.registro_venta_id == id).ToListAsync();//mod300126

            var viewModel = new DetallesRVViewModel
            {
                ListaItems = lista,
                Fecha =a.Fecha,
                Valor_Venta=a.Valor_Venta,
                Cliente=a.ClientesRV.nombres +" "+ a.ClientesRV.apellidos,
                Usuario=a.UsuarioRV.nombres + " "+ a.UsuarioRV.apellidos,
                Tipo_Pago=a.Tipo_PagoRV.Nombre,   
            };

            return View(viewModel);
        }

        public  async Task <IActionResult> descarcargarpdf(int id) {

            var a = await _dbContext.Registro_VentaDBC.Include(o => o.Tipo_PagoRV).
                Include(o => o.ClientesRV).IgnoreQueryFilters().
                Include(o => o.UsuarioRV).IgnoreQueryFilters().FirstOrDefaultAsync(m => m.Id_Registro == id);
            List<detalle_registro_venta> lista = await _dbContext.Detalle_RegistroDBC.Include(o => o.Registro_VentaDRV)
                .Include(o => o.ProductosDRV).Where(c => c.registro_venta_id == id).ToListAsync();
            var viewModel = new DetallesRVViewModel
            {
                ListaItems = lista,
                Fecha = a.Fecha,
                Valor_Venta = a.Valor_Venta,
                Cliente = a.ClientesRV.nombres + " " + a.ClientesRV.apellidos,
                Usuario = a.UsuarioRV.nombres + " " + a.UsuarioRV.apellidos,
                Tipo_Pago = a.Tipo_PagoRV.Nombre,
                Id_Registro= a.Id_Registro,//
            };

            if (a == null) {
                return NotFound();
            }
            var pdfbytes = _pdfservice.GenerarPdf(viewModel);
            return File (pdfbytes,"aplication/pdf", $"{viewModel.Cliente}.pdf");
        }

      
    }
}
