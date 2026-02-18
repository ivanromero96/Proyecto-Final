using Proyecto_Papelería_Mundo.ViewModel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProyectoPapeleriaMundo.QuestPDF
{
    public class PDFservice : IPDFservice
    {
        public byte[] GenerarPdf(DetallesRVViewModel detallesRVViewModel)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(20));
                    page.Header().Column(col => {
                        col.Item().AlignCenter().Row(row =>
                        {
                            row.RelativeItem();
                            row.ConstantItem(100).Image(@"wwwroot/Imagenes/img.png").FitWidth();
                            row.RelativeItem();
                        });
                        col.Item().AlignCenter().Text("Factura de venta").SemiBold().FontSize(27).FontColor("#222A35");                      
                    });

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Item().LineHorizontal(4).LineColor("#222A35");
                            x.Spacing(2);
                            x.Item().AlignCenter().Text($"Datos de la Venta").SemiBold().FontSize(14).FontColor("#222A35");
                            x.Item().Text($"Fecha: " + detallesRVViewModel.Fecha.ToString("d")).FontSize(12);
                            x.Item().Text($"Vendedor: "+detallesRVViewModel.Usuario).FontSize(12);
                            x.Item().Text($"Cliente: "+detallesRVViewModel.Cliente).FontSize(12);
                            x.Item().Text($"Tipo de pago: " + detallesRVViewModel.Tipo_Pago).FontSize(12);
                            x.Item().Text($"").FontSize(12);
                            x.Item().LineHorizontal(4).LineColor("#222A35");
                            x.Item().Text($"Productos").AlignCenter().SemiBold().FontSize(14).FontColor("#222A35");
                            x.Item().Table(l => {
                                l.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(230);
                                    columns.RelativeColumn(70);
                                    columns.RelativeColumn(70);
                                    columns.RelativeColumn(70);
                                });
                                l.Header(header =>
                                {
                                    header.Cell().Text("Nombre").SemiBold().FontSize(12).FontColor("#222A35");
                                    header.Cell().Text("Precio/fecha").SemiBold().FontSize(12).FontColor("#222A35");
                                    header.Cell().Text("Cantidad").SemiBold().FontSize(12).FontColor("#222A35");
                                    header.Cell().Text("Subtotal").SemiBold().FontSize(12).FontColor("#222A35");
                                });
                                foreach (var item in detallesRVViewModel.ListaItems)
                                {
                                    x.Spacing(2);
                                    l.Cell().Text(item.ProductosDRV.nombre).FontSize(12);
                                    l.Cell().Text(item.valor_unidad_dia.ToString("C")).FontSize(12);
                                    l.Cell().Text(item.cantidad_vendida).FontSize(12);
                                    l.Cell().Text(item.valor_cantidad.ToString("C")).FontSize(12);                                 
                                }
                            });
                            x.Item().LineHorizontal(4).LineColor("#222A35");
                            x.Item().AlignCenter().Row(row =>
                            {
                                row.RelativeItem(230);
                                row.RelativeItem(70);
                                row.RelativeItem(65).Text($"Total: ").AlignRight().SemiBold().FontSize(12).FontColor("#222A35");
                                row.RelativeItem(75).Text($""+detallesRVViewModel.Valor_Venta.ToString("C")).AlignLeft().SemiBold().FontSize(12);
                            });
                        });                  
                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.Span("Papelería Mundo - Diagonal 1A #5-18 sur Facatativá - 8425712\n").FontSize(12);
                            x.Span("Page ").FontSize(12);
                            x.CurrentPageNumber().FontSize(12);
                        });
                });         
            });       
            using var stream = new MemoryStream();
            document.GeneratePdf(stream);
            return stream.ToArray();
        }
    }
}
