using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Controllers;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PruebasUnitariasPMNunit
{
    [TestFixture]
    internal class RegistrosVentasControllerTets
    {
        private PMDBContext _context;
#pragma warning disable NUnit1032
        private RegistrosVentasController _controller;
#pragma warning disable NUnit1032

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<PMDBContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new PMDBContext(options);

            var ProductoEjemplo = new productos
            {
                id = 1,referencia = "B1",nombre = "Borrador",cantidad_disponible = 10,precio = 1000
            };
            _context.producto.Add(ProductoEjemplo);

            var ProductoEjemplo2 = new productos
            {
                id = 2,referencia = "T1",nombre = "Tajalápiz",cantidad_disponible = 10,precio = 1500
            };
            _context.producto.Add(ProductoEjemplo2);
            _context.SaveChanges();

            var rol = new rol_usuario { id_rol = 1, Nombre_rol = "Admin" };
            var rol2 = new rol_usuario { id_rol = 2, Nombre_rol = "Cajero" };
            _context.Rol_s.AddRange(rol, rol2);
            _context.SaveChanges();

            var usuario = new usuario
            {
                id_usuario = 1,
                correo = "oscarbanban2009@hotmail.com",
                contraseña = "123456",
                nombres = "Oscar",
                apellidos = "Romero",
                dirección = "Diagonal 1A #5-19 sur",
                teléfono = "3212016487",
                número_documento = 1070975695,
                rol = rol
            };
            _context.usuariod.Add(usuario);

            var cliente = new clientes
            {
                id_clientes = 1,
                correo = "cliente@test.com",
                nombres = "Juan",
                apellidos = "Pérez",
                dirección = "Calle 123",
                teléfono = "3212016487",
                número_documento = 1234567890
            };
            _context.cliente.Add(cliente);

            var tipoPago = new Tipo_Pago { Id_Tipo_Pago = 1, Nombre = "Efectivo" };
            _context.Tipo_PagoDBC.Add(tipoPago);

            var registro = new Registro_Venta
            {
                Id_Registro = 1,
                Fecha = DateTime.Now,
                Valor_Venta = 1000,
                Cliente_Id = 1,
                Usuario_Id = 1,
                Tipo_Pago_Id = 1
            };
            _context.Registro_VentaDBC.Add(registro);
            _context.SaveChanges();

            var LCEjemplo = new ListaCompra
            {
                id = 1,productos_id = 1,cantidad_solicitada = 1,precio = 1000,precio_cantidad = 1000,
            };
            _context.ListaDBC.Add(LCEjemplo);
            _context.SaveChanges();

            //var detallesRVEjemplo = new detalle_registro_venta
            //{
            //    id_detalle=1,
            //    valor_unidad_dia=1000,
            //    cantidad_vendida=1,
            //    valor_cantidad=1000,
            //    productos_id = 1,
            //    registro_venta_id= 1,
            //};
            //_context.Detalle_RegistroDBC.Add(detallesRVEjemplo);
            //_context.SaveChanges();

            _controller = new RegistrosVentasController(_context);

            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
        new Claim(ClaimTypes.Name, "usuarioPrueba"),
        new Claim(ClaimTypes.Role, "Administrador")
            }, "mock"));
            var httpContext = new DefaultHttpContext{User = user};
            _controller.ControllerContext = new ControllerContext{HttpContext = httpContext};
        }

        [Test]
        public async Task PruebaVerListaR()
        {
            var resultado = await _controller.Index();
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe devolver los registros de ventas");

            var modelo = vista.Model as List<Registro_Venta>;
            Assert.IsNotNull(modelo, "El modelo debe traer la lista de registros");
            Assert.That(modelo.Count, Is.GreaterThan(0), "La cantidad de registros debe ser mayor a 0");
            TestContext.WriteLine($"Hay {modelo.Count} registro");

            var registro = modelo.First();
            Assert.IsNotNull(registro.ClientesRV, "El cliente relacionado no fue incluido.");
            Assert.IsNotNull(registro.UsuarioRV, "El usuario relacionado no fue incluido.");
            Assert.IsNotNull(registro.Tipo_PagoRV, "El tipo de pago relacionado no fue incluido.");

            TestContext.WriteLine($"Se encontró {modelo.Count} registro.");
        }

        [Test]
        public async Task CalcularTotal() {
            var resultado = _controller.Suma();
            Assert.IsNotNull(resultado, "No se calcula el total");
            Assert.That(resultado, Is.EqualTo(1000));
            TestContext.WriteLine($"El valor de la ventas es de {resultado}");      
        }

        [Test]
        public async Task PruebaAgregarregistro()
        {
            var NRV = new Registro_VentaVM
            {
                Cliente_Id= 1234567890,
                Usuario_Id= 1070975695,
                Tipo_Pago_Id=1,
            };
            var resultado = await _controller.Create(NRV);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono al metodo de vaciar lista");
            Assert.That(redireccion.ActionName, Is.EqualTo("DeleteAll"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("RegistrosVentas"));

            var rv =_context.Registro_VentaDBC.ToList();
            Assert.That(rv.Count, Is.GreaterThan(0), "Debe guardar el registro");
            TestContext.WriteLine($"Se agrego el registro");

            var drv = _context.Detalle_RegistroDBC.ToList();
            Assert.That(rv.Count, Is.GreaterThan(0), "Debe guardar detalles");
            TestContext.WriteLine($"Se guardaron los detalles del registro");
        }

        [Test]
        public async Task PruebaEliminarRegistro()
        {
            var id = 1;
            var vm = new Registro_Venta { };
            var resultado = await _controller.Delete(id, vm);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a lista de registros");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("RegistrosVentas"));

            var productoEliminado = _context.Registro_VentaDBC.FirstOrDefaultAsync(c => c.Id_Registro == id);
            Assert.IsNotNull(productoEliminado, "El registro no se elimino");
            TestContext.WriteLine("El registro fue eliminado exitosamente");
        }

        [TearDown]
        public void TeamDown(){_context?.Dispose();_controller = null;}
    }
}
