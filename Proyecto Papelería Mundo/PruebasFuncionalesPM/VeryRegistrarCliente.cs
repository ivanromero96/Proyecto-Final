using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PruebasFuncionalesPM
{
    public class VeryRegistrarCliente
    {
        [Fact]
        public async Task CrearClienteYVerLista()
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


            await page.GotoAsync("https://localhost:7136/Home/Index");
            await page.ClickAsync("#mcli");

            await page.GotoAsync("https://localhost:7136/Clientes/Index");
            await page.ClickAsync("#reclie");

            await page.GotoAsync("https://localhost:7136/Clientes/Create");
            
            await page.FillAsync("#ccc", "11435376");
            await page.FillAsync("#nc", "Eduardo");
            await page.FillAsync("#ac", "León");
            await page.FillAsync("#tc", "3204717438");
            await page.FillAsync("#dirc", "Diagonal 1A#5-19 sur");
            await page.FillAsync("#emac", "luiseduardoromero15@hotmail.com");


            await page.WaitForSelectorAsync("#btngc");
            await page.ClickAsync("#btngc");
            await page.WaitForURLAsync("**/Clientes/Index");
            Assert.Contains("/Clientes/Index", page.Url);

            //await page.WaitForTimeoutAsync(5000);

            Console.WriteLine("Registro de cliente exitoso");
            //await Task.Delay(-1); 
        }
    }
}
