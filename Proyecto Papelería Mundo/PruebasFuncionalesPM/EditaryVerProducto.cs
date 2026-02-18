using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;


namespace PruebasFuncionalesPM
{
    public class EditaryVerProducto
    {

        [Fact]
        public async Task EditarDatosProducto()
        {
            using var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Channel = "chrome",
                SlowMo = 300
            });

            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            await page.GotoAsync("https://localhost:7136/");
            await page.FillAsync("input[placeholder='Ingrese su correo']", "oscarbanban2009@hotmail.com");
            await page.FillAsync("input[placeholder='Ingrese su contraseña']", "123456");
            await page.ClickAsync("button[type='submit']");
            await page.WaitForURLAsync("**/Home/Index");

            await page.ClickAsync("#mip");
            await page.WaitForSelectorAsync("tr:has-text('Marcador rojo') >> text=Editar");
            await page.ClickAsync("tr:has-text('Marcador rojo') >> text=Editar");

            await page.FillAsync("#e1", "Mr");
            await page.FillAsync("#e2", "Marcador rojo");
            await page.FillAsync("#e3", "1000");
            await page.FillAsync("#e4", "10");

            await page.ClickAsync("#bpe");
            await page.WaitForURLAsync("**/Productos/ListarProductos");

            Assert.Contains("/Productos/ListarProductos", page.Url);
            Console.WriteLine("Producto editado");

            await context.CloseAsync();
            await browser.CloseAsync();
        }

    }
}
