using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebasFuncionalesPM
{
    public class EditarYVerClienteTest
    {
        [Fact]
        public async Task EditarDatosclientes()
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
            await page.WaitForSelectorAsync("tr:has-text('Gladis') >> text=Editar");
            await page.ClickAsync("tr:has-text('Gladis') >> text=Editar");

            await page.FillAsync("#edc1", "11639569");
            await page.FillAsync("#edc2", "Gladis");
            await page.FillAsync("#edc3", "Rentería");
            await page.FillAsync("#edc4", "320587465");
            await page.FillAsync("#edc5", "calle 1b #3-12");
            await page.FillAsync("#edc6", "RenteríaGladis@gmail.com");

            await page.ClickAsync("#edc7");
            await page.WaitForURLAsync("**/Clientes/Index");

            Assert.Contains("/Clientes/Index", page.Url);
            Console.WriteLine("Datos del cliente editados");

            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }
}
