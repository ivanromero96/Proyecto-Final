using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public class ListaCompraControllertests
    {
        private PMDBContext _context;
#pragma warning disable NUnit1032
        private ListaCompraController _controller;
#pragma warning disable NUnit1032

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<PMDBContext>().
                UseInMemoryDatabase(databaseName: Guid.NewGuid().
                ToString()).Options;
            _context = new PMDBContext(options);

            var ProductoEjemplo = new productos
            {
                id = 1,referencia = "B1",nombre = "Borrador",cantidad_disponible = 10,precio = 1000
            };
            _context.producto.Add(ProductoEjemplo);
            _context.SaveChanges();

            var ProductoEjemplo2 = new productos
            {
                id = 2,referencia = "T1",nombre = "Tajalápiz",cantidad_disponible = 10,precio = 1500
            };
            _context.producto.Add(ProductoEjemplo2);
            _context.SaveChanges();

            var LCEjemplo = new ListaCompra
            {
                id = 1,
                productos_id= 1,
                cantidad_solicitada = 1,
                precio = 1000,
                precio_cantidad = 1000,
                
            };
            _context.ListaDBC.Add(LCEjemplo);
            _context.SaveChanges();

            _controller = new ListaCompraController(_context);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public async Task PruebaVerLista()
        {
            var buscar = "";
            var resultado = await _controller.Index(buscar);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe devolver la lista de compras");

            var modelo = vista.Model as List<ListaCompra>;
            Assert.IsNotNull(modelo, "El modelo debe traer la lista de compras");
            Assert.That(modelo.Count, Is.GreaterThan(0), "La cantidad de productos debe ser mayor a 0");
            TestContext.WriteLine($"Hay {modelo.Count} productos en la lista.");
        }

        [Test]
        public async Task PruebaAgregarProducto()
        {
            var id = 2;
            var nuevoProducto = new ListaCompra
            {
              cantidad_solicitada=1,          
            };
            var resultado = await _controller.Create(id,nuevoProducto);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a la vista Lista de compras");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("ListaCompra"));

            var usuarioRegistrado = await _context.ListaDBC.FirstOrDefaultAsync(c => c.productos_id == id);
            Assert.IsNotNull(usuarioRegistrado, "no se agrego a la lista");
            Assert.That(usuarioRegistrado.productos_id, Is.EqualTo(2));
            Assert.That(usuarioRegistrado.precio, Is.EqualTo(1500));

            TestContext.WriteLine($"Se agrego el producto");
        }

        [Test]
        public async Task pruebaEditarCantidadProducto()
        {
            var id = 1;
            var modelo = new ListaCompra
            {
                cantidad_solicitada = 3
            };
            var resultado = await _controller.Edit(id, modelo);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a lista de compras");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("ListaCompra"));

            var cantidadActualizada = await _context.ListaDBC.FirstOrDefaultAsync(c => c.id == id);
            Assert.IsNotNull(cantidadActualizada, "La cantidad no se actualizo");
            Assert.That(cantidadActualizada.cantidad_solicitada, Is.EqualTo(3));
            Assert.That(cantidadActualizada.precio_cantidad, Is.EqualTo(3000));
            TestContext.WriteLine($"Datos actualizados");
        }
        [Test]
        public async Task PruebaQuitarProductoListaCompra()
        {
            var id = 1;
            var vm = new ListaCompra { };
            var resultado = await _controller.Delete(id, vm);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a lista de compras");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("ListaCompra"));

            var productoEliminado = _context.ListaDBC.FirstOrDefaultAsync(c => c.id == id);
            Assert.IsNotNull(productoEliminado, "El producto no se elimino de la lista");
            TestContext.WriteLine($"El producto fue eliminado de la lista exitosamente");
        }

        [TearDown]
        public void TeamDown()
        {
            _context?.Dispose();
            _controller = null;
        }
    }
}
