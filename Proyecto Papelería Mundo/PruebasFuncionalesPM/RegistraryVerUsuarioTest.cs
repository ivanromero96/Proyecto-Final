using Microsoft.Playwright;
using System;
using System.Threading.Tasks;
using Xunit;

namespace PruebasFuncionalesPM
{
    public class RegistrarUsuarioTest
    {
        [Fact]
        public async Task CrearUsuarioYVerLista()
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

         
            await page.GotoAsync("https://localhost:7136/Usuario/Create");


        
            await page.FillAsync("#cc", "20369621");
            await page.FillAsync("input[placeholder='Ingrese nombre']", "Margarita");
            await page.FillAsync("#ape", "Moreno");
            await page.FillAsync("#tel", "3108142501");
            await page.FillAsync("#dir", "Diagonal 1A#5-19 sur");
            await page.FillAsync("#ema", "margaritamr1271@gmail.com");
            await page.FillAsync("#con", "123456"); 

            await page.SelectOptionAsync("#rol", new[] { "2" }); 

            await page.WaitForSelectorAsync("#ru");
            await page.ClickAsync("#ru");
            await page.WaitForURLAsync("**/Usuario/Index");
            Assert.Contains("/Usuario/Index", page.Url);

            //await page.WaitForTimeoutAsync(5000);

            Console.WriteLine("Registro de usuario exitoso");
            //await Task.Delay(-1); 
        }
    }
}

