using System;
using System.Collections.Generic;
using System.IO;
using AetherAndIron.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace AetherAndIron.Services
{

    public static class InvoiceService
    {

        private static readonly string InvoiceFolder =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Invoices");


        public static string GenerateInvoice(Sale sale, List<CartItem> cartItems, User cashier)
        {

            QuestPDF.Settings.License = LicenseType.Community;


            Directory.CreateDirectory(InvoiceFolder);


            string fileName = $"INV-{sale.SaleId:D4}.pdf";
            string fullPath = Path.Combine(InvoiceFolder, fileName);
            string relativePath = Path.Combine("Invoices", fileName);

            Document.Create(container =>
            {
                container.Page(page =>
                {

                    page.Size(PageSizes.A4);
                    page.Margin(40, Unit.Point);


                    page.Background().Background(Colors.Blue.Darken4);


                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {

                            row.RelativeItem().Text("⚙ AETHER & IRON")
                                .FontSize(28)
                                .Bold()
                                .FontColor(Colors.Amber.Medium);


                            row.ConstantItem(150).AlignRight().Column(c =>
                            {
                                c.Item().Text($"INV-{sale.SaleId:D4}")
                                    .FontSize(16)
                                    .FontColor(Colors.Amber.Lighten2);
                                c.Item().Text("CERTIFICATE OF ACQUISITION")
                                    .FontSize(8)
                                    .FontColor(Colors.Grey.Medium);
                            });
                        });


                        col.Item().PaddingVertical(4)
                            .LineHorizontal(1)
                            .LineColor(Colors.Amber.Medium);

                        col.Item().PaddingTop(2)
                            .Text("Purveyors of Rare Clockwork, Alchemical Curiosities & Aetheric Relics")
                            .Italic()
                            .FontColor(Colors.Grey.Lighten1)
                            .FontSize(9);
                    });

                    page.Content().PaddingTop(20).Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text($"Date of Transaction:")
                                    .FontColor(Colors.Grey.Lighten2).FontSize(9);
                                c.Item().Text(sale.SaleDate.ToString("MMMM dd, yyyy — HH:mm"))
                                    .FontColor(Colors.White).FontSize(11);
                            });

                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Presided Over By:")
                                    .FontColor(Colors.Grey.Lighten2).FontSize(9);
                                c.Item().Text(cashier.FullName)
                                    .FontColor(Colors.White).FontSize(11);
                            });
                        });

                        col.Item().PaddingVertical(12);

                        col.Item().Table(table =>
                        {

                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn(5); // Item name
                                cols.RelativeColumn(2); // Category
                                cols.RelativeColumn(1); // Qty
                                cols.RelativeColumn(2); // Unit Price
                                cols.RelativeColumn(2); // Subtotal
                            });


                            static IContainer HeaderCell(IContainer c) =>
                                c.Background(Colors.Amber.Medium)
                                 .PaddingHorizontal(6)
                                 .PaddingVertical(4);

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("ARTIFACT").Bold().FontSize(9);
                                header.Cell().Element(HeaderCell).Text("CATEGORY").Bold().FontSize(9);
                                header.Cell().Element(HeaderCell).AlignCenter().Text("QTY").Bold().FontSize(9);
                                header.Cell().Element(HeaderCell).AlignRight().Text("UNIT PRICE").Bold().FontSize(9);
                                header.Cell().Element(HeaderCell).AlignRight().Text("SUBTOTAL").Bold().FontSize(9);
                            });


                            bool isEvenRow = false;
                            foreach (var item in cartItems)
                            {

                                var rowBg = isEvenRow ? Colors.Blue.Darken3 : Colors.Blue.Darken4;
                                isEvenRow = !isEvenRow;

                                IContainer DataCell(IContainer c) =>
                                    c.Background(rowBg)
                                     .BorderBottom(0.5f)
                                     .BorderColor(Colors.Blue.Darken2)
                                     .PaddingHorizontal(6)
                                     .PaddingVertical(5);

                                table.Cell().Element(DataCell)
                                    .Text(item.ItemName).FontColor(Colors.White).FontSize(9);

                                table.Cell().Element(DataCell)
                                    .Text(item.Category).FontColor(Colors.Amber.Lighten3).FontSize(9);

                                table.Cell().Element(DataCell).AlignCenter()
                                    .Text(item.Quantity.ToString()).FontColor(Colors.White).FontSize(9);

                                table.Cell().Element(DataCell).AlignRight()
                                    .Text($"¤ {item.UnitPrice:N2}").FontColor(Colors.White).FontSize(9);

                                table.Cell().Element(DataCell).AlignRight()
                                    .Text($"¤ {item.Subtotal:N2}").FontColor(Colors.Amber.Medium).FontSize(9).Bold();
                            }
                        });

                        col.Item().PaddingTop(8).AlignRight().Row(row =>
                        {
                            row.AutoItem().Text("TOTAL GOLD RENDERED: ")
                                .FontColor(Colors.Amber.Lighten2)
                                .FontSize(13);
                            row.AutoItem().Text($"¤ {sale.TotalAmount:N2}")
                                .FontColor(Colors.Amber.Medium)
                                .Bold()
                                .FontSize(16);
                        });


                        col.Item().PaddingTop(30).BorderTop(0.5f).BorderColor(Colors.Amber.Darken3)
                            .PaddingTop(8)
                            .Text("This certificate confirms the lawful transfer of the above artifacts " +
                                  "from the vaults of Aether & Iron to the bearer. All sales are final. " +
                                  "The proprietors assume no responsibility for temporal anomalies, " +
                                  "alchemical side-effects, or unsolicited automaton uprisings.")
                            .FontSize(7)
                            .Italic()
                            .FontColor(Colors.Grey.Medium);
                    });

                    page.Footer().Row(row =>
                    {
                        row.RelativeItem()
                            .Text("© Aether & Iron — Est. in the Age of Steam")
                            .FontColor(Colors.Grey.Darken2)
                            .FontSize(8);

                        row.ConstantItem(100).AlignRight()
                            .Text(text =>
                            {

                                text.CurrentPageNumber()
                                    .FontColor(Colors.Grey.Darken2)
                                    .FontSize(8);
                                text.Span(" / ")
                                    .FontColor(Colors.Grey.Darken2)
                                    .FontSize(8);
                                text.TotalPages()
                                    .FontColor(Colors.Grey.Darken2)
                                    .FontSize(8);
                            });
                    });
                });
            })
            .GeneratePdf(fullPath);

            return relativePath;
        }
    }
}
