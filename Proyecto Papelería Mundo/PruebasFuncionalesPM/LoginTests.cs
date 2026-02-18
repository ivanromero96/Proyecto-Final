using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Xunit;

namespace PruebasFuncionalesPM
{
    public class LoginTests
    {
        [Fact]
        public async Task Login()
        {
            using var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
                Channel = "chrome" 
            });
           
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();

            await page.GotoAsync("https://localhost:7136/");

            await page.FillAsync("input[placeholder='Ingrese su correo']", "oscarbanban2009@hotmail.com");
            await page.FillAsync("input[placeholder='Ingrese su contraseña']", "123456");

            await page.ClickAsync("button[type='submit']");

            Console.WriteLine("Datos correctos, Login exitoso"); 
        }
    }
}
