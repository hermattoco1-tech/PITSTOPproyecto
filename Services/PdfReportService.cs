using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using PitStop.API.Models;

namespace PitStop.API.Services
{
    public class PdfReportService
    {
        public byte[] GenerarReporteFactura(Factura factura, OrdenTrabajo orden)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.MarginHorizontal(1, Unit.Centimetre);
                    page.MarginVertical(1, Unit.Centimetre);

                    page.Header().ShowOnce().Row(row =>
                    {
                        row.RelativeColumn().Text("🚗 PITSTOP")
                            .FontSize(24)
                            .Bold();

                        row.RelativeColumn().AlignRight().Text("FACTURA")
                            .FontSize(16)
                            .Bold();
                    });

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);

                        col.Item().Row(row =>
                        {
                            row.RelativeColumn().Column(c =>
                            {
                                c.Item().Text("Número:").Bold();
                                c.Item().Text(factura.Numero);
                                c.Item().PaddingTop(10);
                                c.Item().Text("Orden de Trabajo:").Bold();
                                c.Item().Text(orden.Numero);
                            });

                            row.RelativeColumn().AlignRight().Column(c =>
                            {
                                c.Item().Text("Fecha:").Bold();
                                c.Item().Text(DateTime.Now.ToString("dd/MM/yyyy"));
                                c.Item().PaddingTop(10);
                                c.Item().Text("Estado:").Bold();
                                c.Item().Text(factura.Estado);
                            });
                        });

                        col.Item().PaddingTop(20).BorderBottom(1);

                        col.Item().PaddingTop(20).Column(c =>
                        {
                            c.Item().Text("Detalles:").FontSize(12).Bold();
                            c.Item().Text($"Motivo: {orden.Motivo}");
                            c.Item().Text($"Kilometraje: {orden.KmIngreso} km");
                        });

                        col.Item().PaddingTop(30).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn();
                                columns.RelativeColumn();
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("2F2F2F")
                                    .Text("Concepto").FontColor("FFFFFF").Bold();
                                header.Cell().Background("2F2F2F")
                                    .AlignRight().Text("Monto").FontColor("FFFFFF").Bold();
                            });

                            table.Cell().Text("Subtotal");
                            table.Cell().AlignRight().Text($"${factura.Subtotal:F2}");

                            table.Cell().Text("IVA (13%)");
                            table.Cell().AlignRight().Text($"${factura.IVA:F2}");

                            table.Cell().Background("EEEEEE").Text("Total").Bold();
                            table.Cell().Background("EEEEEE").AlignRight().Text($"${factura.Total:F2}").Bold();
                        });

                        col.Item().PaddingTop(30).Column(c =>
                        {
                            c.Item().Text("Gracias por su compra").FontSize(10).Italic();
                        });
                    });
                });
            });

            return documento.GeneratePdf();
        }

        public byte[] GenerarReporteOrdenesTrabajo(List<OrdenTrabajo> ordenes)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var documento = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.MarginHorizontal(1, Unit.Centimetre);
                    page.MarginVertical(1, Unit.Centimetre);

                    page.Header().ShowOnce().Row(row =>
                    {
                        row.RelativeColumn().Text("🚗 PITSTOP - Reporte de Órdenes")
                            .FontSize(20)
                            .Bold();
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingTop(20).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(1);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Background("2F2F2F")
                                    .Text("Número").FontColor("FFFFFF").Bold();
                                header.Cell().Background("2F2F2F")
                                    .Text("Motivo").FontColor("FFFFFF").Bold();
                                header.Cell().Background("2F2F2F")
                                    .Text("KM").FontColor("FFFFFF").Bold();
                                header.Cell().Background("2F2F2F")
                                    .Text("Estado").FontColor("FFFFFF").Bold();
                            });

                            foreach (var orden in ordenes)
                            {
                                table.Cell().BorderBottom(1).Text(orden.Numero);
                                table.Cell().BorderBottom(1).Text(orden.Motivo ?? "N/A");
                                table.Cell().BorderBottom(1).Text(orden.KmIngreso.ToString());
                                table.Cell().BorderBottom(1).Text(orden.Estado ?? "N/A");
                            }
                        });

                        col.Item().PaddingTop(30).Text($"Total de órdenes: {ordenes.Count}")
                            .FontSize(10)
                            .Italic();
                    });
                });
            });

            return documento.GeneratePdf();
        }
    }
}
