using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebasFuncionalesPM
{
    public class EditarYVerUsuarios
    {
        [Fact]
        public async Task EditarDatosUsuario()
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

            await page.ClickAsync("#mius");
            await page.WaitForSelectorAsync("tr:has-text('Stefania') >> text=Editar");
            await page.ClickAsync("tr:has-text('Stefania') >> text=Editar");

            await page.FillAsync("#ed1", "1036596522");
            await page.FillAsync("#ed2", "Stefania");
            await page.FillAsync("#ed3", "Romero");
            await page.FillAsync("#ed4", "3227303559");
            await page.FillAsync("#ed5", "Diagonal 1A #5-17 sur");
            await page.FillAsync("#ed6", "pompili@hotmail.com");
            await page.SelectOptionAsync("#ed7", new[] { "1" });

            await page.ClickAsync("#btnped");
            await page.WaitForURLAsync("**/Usuario/Index");

            Assert.Contains("/Usuario/Index", page.Url);
            Console.WriteLine("Datos del usuario editados");

            await context.CloseAsync();
            await browser.CloseAsync();
        }
    }
}
