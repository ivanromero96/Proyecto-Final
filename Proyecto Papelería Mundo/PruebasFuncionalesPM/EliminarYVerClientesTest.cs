using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebasFuncionalesPM
{
    public class EliminarYVerClientesTest
    {
        [Fact]
        public async Task VeryEliminarCliente()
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

            await page.ClickAsync("#mcli");
            await page.WaitForSelectorAsync("tr:has-text('Carmenza') >> text=Eliminar");
            await page.ClickAsync("tr:has-text('Carmenza') >> text=Eliminar");

            await page.ClickAsync("#btnec");
            await page.WaitForURLAsync("**/Clientes/Index");

            Assert.Contains("/Clientes/Index", page.Url);
            Console.WriteLine("Cliente Eliminado");

            await context.CloseAsync();
            await browser.CloseAsync();

        }
    }
}
