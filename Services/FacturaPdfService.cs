using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PitStop.API.Services
{
    public class FacturaPdfService
    {
        public void GenerarFactura(
            string numeroFactura,
            decimal subtotal,
            decimal iva,
            decimal total)
        {
            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Content().Column(col =>
                    {
                        col.Item().Text(
                            "FACTURA PITSTOP");

                        col.Item().Text(
                            $"Factura: {numeroFactura}");

                        col.Item().Text(
                            $"Subtotal: {subtotal}");

                        col.Item().Text(
                            $"IVA: {iva}");

                        col.Item().Text(
                            $"Total: {total}");
                    });
                });
            })
            .GeneratePdf(
                $"Factura_{numeroFactura}.pdf");
        }
    }
}
