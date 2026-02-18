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
    internal class ProductosControllerTests
    {
        private PMDBContext _context;
#pragma warning disable NUnit1032
        private ProductosController _controller;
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
               id=1,
               referencia= "B1",
               nombre= "Borrador",
               cantidad_disponible=10,
               precio= 1000
            };
            _context.producto.Add(ProductoEjemplo);
            _context.SaveChanges();

            _controller = new ProductosController(_context);
            _controller.ControllerContext = new ControllerContext 
            {
                HttpContext=new DefaultHttpContext()
            };
        }

        [Test]
        public async Task PruebaVerProductos()
        {
            var buscar = "";
            var resultado = await _controller.ListarProductos(buscar);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe devolver la lista de productos registrados");

            var modelo = vista.Model as List<productos>;
            Assert.IsNotNull(modelo, "El modelo no trae lista de los productos");
            Assert.That(modelo.Count, Is.GreaterThan(0), "La cantidad de productos debe ser mayor a 0");
            TestContext.WriteLine($"Hay registrados :{modelo.Count} productos.");
        }

        [Test]
        public async Task PruevaVerDetallesProducto()
        {
            var id = 1;
            var resultado = await _controller.Details(id);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe volver vista de detalles");

            var modelo = vista.Model as productos;
            Assert.IsNotNull(vista, "Los datos se devuelven mediante el modelo clientes");

            Assert.That(modelo.id, Is.EqualTo(1));
            Assert.That(modelo.nombre, Is.EqualTo("Borrador"));
            TestContext.WriteLine($"Se ven los detalles del usuario:{modelo.nombre}");
        }

        [Test]
        public async Task PruebaCrearProducto()
        {
            var nuevoProducto = new productosViewModel
            {
                id = 2,
                referencia = "T1",
                nombre = "Tajalápiz",
                cantidad_disponible = 10,
                precio = 1000
            };
            var resultado = await _controller.AgregarProducto(nuevoProducto);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a la vista Listar productos");
            Assert.That(redireccion.ActionName, Is.EqualTo("ListarProductos"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Productos"));
            TestContext.WriteLine($"Se registro el producto");
        }

        [Test]
        public async Task pruebaEditarProducto()
        {
            var id = 1;
            var modelo = new productos
            {
                id = 1,
                referencia = "B1",
                nombre = "Borrador",
                cantidad_disponible = 10,
                precio = 2000
            };
            var resultado = await _controller.Edit(id, modelo);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a listar productos");
            Assert.That(redireccion.ActionName, Is.EqualTo("ListarProductos"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Productos"));

            var usuarioActualizado = await _context.producto.FirstOrDefaultAsync(c => c.id == id);
            Assert.IsNotNull(usuarioActualizado, "Los datos no actualizaron");
            Assert.That(usuarioActualizado.nombre, Is.EqualTo("Borrador"));
            Assert.That(usuarioActualizado.precio, Is.EqualTo(2000));
            TestContext.WriteLine($"Datos actualizados");
        }

        [Test]
        public async Task PruebaEliminarProducto()
        {
            var id = 1;
            var vm = new productos { };
            var resultado = await _controller.Delete(id, vm);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a listar productos");
            Assert.That(redireccion.ActionName, Is.EqualTo("ListarProductos"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Productos"));

            var productoEliminado = _context.producto.FirstOrDefaultAsync(c => c.id == id);
            Assert.IsNotNull(productoEliminado, "El producto no se elimino");
            TestContext.WriteLine($"El producto fue eliminado exitosamente");
        }

        [TearDown]
        public void TeamDown()
        {
            _context?.Dispose();
            _controller = null;
        }
    }  
}
