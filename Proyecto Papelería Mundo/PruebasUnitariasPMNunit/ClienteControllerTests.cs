using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging.Abstractions;
using NUnit.Framework.Internal;
using Proyecto_Papelería_Mundo.Controllers;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebasUnitariasPMNunit
{
    [TestFixture]
    public class ClienteControllerTests
    {
        private PMDBContext _context;
#pragma warning disable NUnit1032
        private ClientesController _controller;
#pragma warning restore NUnit1032


        [SetUp]
        public void Setup()
        {
            //base de datos temporal 
            var options = new DbContextOptionsBuilder<PMDBContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            _context = new PMDBContext(options);

            //Crear datos de ejemplo
            var clienteEjemplo = new clientes
            {
                id_clientes = 1,
                correo = "oscarbanban2009@hotmail.com",
                nombres = "Oscar",
                apellidos = "B.",
                dirección = "Calle 123",
                teléfono = "3212016487",
                número_documento = 1070975695,
            };

            _context.cliente.Add(clienteEjemplo);
            _context.SaveChanges();

            //Crear el controlador
            _controller = new ClientesController(_context);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public async Task PruebaVerClientes() {
            var buscar = "";
            var resultado = await _controller.Index(buscar);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe devolver la lista de clientes");

            var modelo = vista.Model as List<clientes>;
            Assert.IsNotNull(modelo, "El modelo devuelve la lista de clientes");
            Assert.That(modelo.Count, Is.GreaterThan(0), "Debe contener minimo un cliente");
            TestContext.WriteLine($"Hay registrados: { modelo.Count} cliente(s).");
        }

        [Test]
        public async Task pruebaDetallesClientes() {
            var id = 1;
            var resultado = await _controller.Details(id);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe devolver la vista de los detalles");

            var modelo = vista.Model as ClientesVM;
            Assert.IsNotNull(modelo, "El modelo se devuelve mediante ClientesVM");

            Assert.That(modelo.id_clientes, Is.EqualTo(1));
            Assert.That(modelo.nombres, Is.EqualTo("Oscar"));         
        }

        [Test]
        public async Task PruebaCreateCliente()
        {
            var newClientes = new ClientesVM
            {
                nombres = "Leonidas",
                apellidos = "Romero",
                número_documento = 1070985695,
                teléfono = "3108142501",
                dirección = "Torre c2 apt 502",
                correo = "leonidas@yaho.com",
                id_clientes = 2,
            };
            var resultado = await _controller.Create(newClientes);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "Debe devolver una redirección");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Clientes"));
            TestContext.WriteLine($"Nombre del cliente registrado: {newClientes.nombres}");
        }

        [Test]
        public async Task PruebaUEditarCliente() {
            var id = 1;
            var modelo = new ClientesVM
            {
                id_clientes = 1,
                correo = "oscarbanban2009@hotmail.com",
                nombres = "Oscar Ivan",
                apellidos = "Romero",
                dirección = "Calle 123",
                teléfono = "3212016487",
                número_documento = 1070975695,
            };

            var resultado = await _controller.Edit(id,modelo);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "Debe devolver una redirección");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Clientes"));


            var clienteActualizado = await _context.cliente.FirstOrDefaultAsync(c => c.id_clientes == id);
            Assert.IsNotNull(clienteActualizado, "El cliente debe existir después de editarse.");
            Assert.That(clienteActualizado.nombres, Is.EqualTo("Oscar Ivan"));
            Assert.That(clienteActualizado.apellidos, Is.EqualTo("Romero"));

            TestContext.WriteLine($"Datos actualizados");
        }

        [Test]
        public async Task PruebaeliminarCliente() {
            var id = 1;
            var modelo = new clientes { };
            var resultado = await _controller.Delete(id,modelo);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "Debe devolver una redirección");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Clientes"));

            var clienteEliminado = await _context.cliente.FirstOrDefaultAsync(c=>c.id_clientes == id);
            Assert.IsNull(clienteEliminado, "El cliente debió ser eliminado de la base de datos");
            TestContext.WriteLine("Cliente Eliminado");
        } 

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
            _controller = null;
        }
    }
}
