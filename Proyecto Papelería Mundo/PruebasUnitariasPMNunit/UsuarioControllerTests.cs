using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Controllers;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PruebasUnitariasPMNunit
{
    [TestFixture]
    internal class UsuarioControllerTests
    {
        private PMDBContext _context;
#pragma warning disable NUnit1032
        private UsuarioController _controller;
#pragma warning disable NUnit1032

        [SetUp]
        public void Setup()
        {
            var options = new DbContextOptionsBuilder<PMDBContext>().
                UseInMemoryDatabase(databaseName: Guid.NewGuid().
                ToString()).Options;
            _context = new PMDBContext(options);

            var rol = new rol_usuario { id_rol = 1, Nombre_rol = "Admin" };
            var rol2 = new rol_usuario { id_rol = 2, Nombre_rol = "Cajero" };
            var UsuarioEjemplo = new usuario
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

            _context.usuariod.Add(UsuarioEjemplo);
            _context.Rol_s.Add(rol);
            _context.Rol_s.Add(rol2);
            _context.SaveChanges();

            _controller= new UsuarioController(_context);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public async Task PruebaVerUsuarios() {
            var buscar = "";
            var resultado = await _controller.Index(buscar);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe devolver la lista de usuarios registrados");

            var modelo = vista.Model as List<usuario>;
            Assert.IsNotNull(modelo, "El modelo debe traer la lista de los usuarios");
            Assert.That(modelo.Count, Is.GreaterThan(0),"La cantidad de usuario debe ser mayor a 0");
            TestContext.WriteLine($"Hay registrados :{modelo.Count} usuarios.");        
        }

        [Test]
        public async Task PruevaVerDetallesUsuario()
        {
            var id = 1;
            var resultado = await _controller.Details(id);
            var vista = resultado as ViewResult;
            Assert.IsNotNull(vista, "Debe volver vista de detalles");

            var modelo = vista.Model as usuario;
            Assert.IsNotNull(vista, "Los datos se devuelven mediante el modelo clientes");

            Assert.That(modelo.id_usuario, Is.EqualTo(1));
            Assert.That(modelo.nombres, Is.EqualTo("Oscar"));
            TestContext.WriteLine($"Se ven los detalles del usuario:{modelo.nombres}");
        }

        [Test]
        public async Task PruebaCrearUsuarios() {
            var nuevoUsuario = new UsuarioVM
            {
                id_usuario = 2,
                correo = "oscarbanban2009@hotmail.com",
                contraseña = "123456",
                nombres = "Valentina",
                apellidos = "Machado",
                dirección = "Carrera 5A #5-11",
                teléfono = "3124016798",
                número_documento = 1070975695,
            };
            var resultado = await _controller.Create(nuevoUsuario);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono a la vista Index");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Usuario"));
            TestContext.WriteLine($"Se registro el usuario");
        }

        [Test]
        public async Task pruebaEditarUsuario() {
            var id = 1;
            var modelo = new usuario
            {
                id_usuario = 1,
                correo = "oscarbanban2009@hotmail.com",
                contraseña = "123456",
                nombres = "Oscar Ivan",
                apellidos = "Romero Moreno",
                dirección = "Diagonal 1A #5-19 sur",
                teléfono = "3212016487",
                número_documento = 1070975695,
                rol_id = 1
            };
            var resultado = await _controller.Edit(id,modelo);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono al Index");
            Assert.That(redireccion.ActionName,Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName,Is.EqualTo("Usuario"));

            var usuarioActualizado = await _context.usuariod.FirstOrDefaultAsync(c=>c.id_usuario ==id);
            Assert.IsNotNull(usuarioActualizado, "Los datos no actualizaron");
            Assert.That(usuarioActualizado.nombres, Is.EqualTo("Oscar Ivan"));
            Assert.That(usuarioActualizado.apellidos, Is.EqualTo("Romero Moreno"));
            TestContext.WriteLine($"Datos actualizados");
        }

        [Test]
        public async Task PruebaEliminarUsuario() {

            var id = 1;
            var vm = new usuario { };
            var resultado = await _controller.Delete(id, vm);
            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "No redirecciono al Index");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Usuario"));

            var usuarioEliminado = _context.usuariod.FirstOrDefaultAsync(c => c.id_usuario == id);
            Assert.IsNotNull(usuarioEliminado, "El usuario no se elimino");
            TestContext.WriteLine($"El usuario fue eliminado exitosamente");    
        }

        [TearDown]
        public void TeamDown()
        {
            _context?.Dispose();
            _controller = null;
        }
    }
}
