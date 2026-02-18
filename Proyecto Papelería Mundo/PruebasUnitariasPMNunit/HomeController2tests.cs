using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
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
    public class HomeController2tests
    {
        private PMDBContext _context;
#pragma warning disable NUnit1032
        private HomeController _controller;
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
            var rolAdmin = new rol_usuario { id_rol = 1, Nombre_rol = "Admin" };
            var usuarioEjemplo = new usuario
            {
                id_usuario = 1,
                correo = "oscarbanban2009@hotmail.com",
                contraseña = "123456",
                nombres = "Oscar",
                apellidos = "B.",
                dirección = "Calle 123",
                teléfono = "3210000000",
                número_documento = 9999,
                rol = rolAdmin
            };

            _context.Rol_s.Add(rolAdmin);
            _context.usuariod.Add(usuarioEjemplo);
            _context.SaveChanges();

            //Crear el controlador
            _controller = new HomeController(new NullLogger<HomeController>(), _context);
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Test]
        public async Task Login_DatosCorrectos()
        {
            var vm = new LoginVM
            {
                usuario = "oscarbanban2009@hotmail.com",
                Contraseña = "123456"
            };
 
            var resultado = await _controller.Login(vm);

            var redireccion = resultado as RedirectToActionResult;
            Assert.IsNotNull(redireccion, "Debe devolver una redirección");
            Assert.That(redireccion.ActionName, Is.EqualTo("Index"));
            Assert.That(redireccion.ControllerName, Is.EqualTo("Home"));
        }

        [Test]
        public async Task Login_DatosIncorrectos()
        {
            var vm = new LoginVM
            {
                usuario = "usuario@falso.com",
                Contraseña = "mala"
            };

            var resultado = await _controller.Login(vm);

            Assert.IsInstanceOf<ViewResult>(resultado, "Debe recargar la vista");

            var vista = resultado as ViewResult;
            Assert.That(_controller.ViewData["Mensaje"], Is.EqualTo("Datos incorrectos"));
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
            _controller = null;
        }
    }
}

