using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebasFuncionalesPM
{
    public class VeryRegistrarProductos
    {
        [Fact]
        public async Task CrearproductoYVerLista()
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

            await page.ClickAsync("#agrep");

            await page.FillAsync("#nomp", "Sharpie Naranja");
            await page.FillAsync("#refp", "Sn1");
            await page.FillAsync("#cantp", "20");
            await page.FillAsync("#vup", "2500");

            await page.WaitForSelectorAsync("#btnrp");
            await page.ClickAsync("#btnrp");
            await page.WaitForURLAsync("**/Productos/ListarProductos");
            Assert.Contains("/Productos/ListarProductos", page.Url);

            Console.WriteLine("Registro de producto exitoso");

        }
    }
    }
