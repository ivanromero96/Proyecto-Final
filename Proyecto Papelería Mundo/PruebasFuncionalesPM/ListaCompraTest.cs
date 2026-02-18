using Microsoft.Playwright;

namespace PruebasFuncionalesPM
{
    public class ListaCompraTest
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
            await page.ClickAsync("#listac");

            await page.GotoAsync("https://localhost:7136/ListaCompra/Index");
            await page.ClickAsync("#catalogo1");

            await page.GotoAsync("https://localhost:7136/ListaCompra/ListaProductos");
            await page.ClickAsync("tr:has-text('Esfero Negro Bic') >> text=Agregar");
 
            await page.FillAsync("#cantn", "2");
            await page.ClickAsync("#botonalc");
            await page.WaitForURLAsync("**/ListaCompra/Index");

            await page.GotoAsync("https://localhost:7136/ListaCompra/Index");
            await page.ClickAsync("#pai");
            await page.WaitForURLAsync("**/RegistrosVentas/Create");

            await page.GotoAsync("https://localhost:7136/RegistrosVentas/Create");
            await page.FillAsync("#doccp", "1080959515");
            await page.SelectOptionAsync("#rv1", new[] { "2" });

            await page.WaitForSelectorAsync("#payexit");
            await page.ClickAsync("#payexit");
            await page.WaitForURLAsync("**/Home/Index");
            Assert.Contains("/Home/Index", page.Url);
            //await page.WaitForTimeoutAsync(5000);
            Console.WriteLine("Venta exitosa, registro guardado");
            //await Task.Delay(-1); 
        }
    }
}
