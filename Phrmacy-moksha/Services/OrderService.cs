using Pharmacy_system.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Pharmacy_system.Services
{
    public interface IPdfOrderService
    {
        Task<string> GenerateOrderPdfAsync(Order order);
    }

    public class PdfOrderService : IPdfOrderService
    {
        private readonly IWebHostEnvironment _environment;

        public PdfOrderService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> GenerateOrderPdfAsync(Order order)
        {
            var fileName = $"Order_{order.OrderNumber}.pdf";
            var pdfPath = Path.Combine("wwwroot", "pdfs", fileName);

            Directory.CreateDirectory(Path.GetDirectoryName(pdfPath)!);

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    /* ------------------ HEADER ------------------ */
                    page.Header().Row(row =>
                    {
                        // اللوجو على اليسار
                        if (!string.IsNullOrEmpty(order.Pharmacy?.LogoUrl))
                        {
                            var logoPath = Path.Combine(_environment.WebRootPath, order.Pharmacy.LogoUrl.TrimStart('/'));
                            if (System.IO.File.Exists(logoPath))
                            {
                                row.RelativeItem(2).Height(70).Image(logoPath);
                            }
                            else
                            {
                                row.RelativeItem(2).Height(70).Background(Colors.Grey.Lighten2)
                                    .AlignCenter().AlignMiddle().Text("No Logo").FontColor(Colors.Grey.Medium);
                            }
                        }
                        else
                        {
                            row.RelativeItem(2).Height(70).Background(Colors.Grey.Lighten2)
                                .AlignCenter().AlignMiddle().Text("No Logo").FontColor(Colors.Grey.Medium);
                        }

                        // معلومات الصيدلية على اليمين
                        row.RelativeItem(3).Column(col =>
                        {
                            col.Item().Text(text =>
                            {
                                text.Span(order.Pharmacy?.PharmacyName ?? "Unknown Pharmacy")
                                    .SemiBold().FontSize(18).FontColor(Colors.Red.Medium);
                            });

                            col.Item().Text(text =>
                            {
                                text.Span("Address: ").SemiBold().FontSize(9);
                                text.Span(order.Pharmacy?.Address ?? "N/A").FontSize(9);
                            });

                            col.Item().Text(text =>
                            {
                                text.Span("Phone: ").SemiBold().FontSize(9);
                                text.Span(order.Pharmacy?.PhoneNumber ?? "N/A").FontSize(9);
                            });

                            col.Item().Text(text =>
                            {
                                text.Span("Email: ").SemiBold().FontSize(9);
                                text.Span(order.Pharmacy?.Email ?? "N/A").FontSize(9);
                            });
                        });
                    });

                    /* ------------------ CONTENT ------------------ */
                    page.Content().PaddingVertical(15).Column(col =>
                    {
                        col.Spacing(12);

                        // معلومات الطلب الأساسية
                        col.Item().Background(Colors.Grey.Lighten5).Padding(10).Column(infoCol =>
                        {
                            infoCol.Item().Text($"Order #{order.OrderNumber}")
                                .SemiBold().FontSize(16).FontColor(Colors.Red.Medium);

                            infoCol.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Order Date: {order.OrderDate:yyyy-MM-dd HH:mm}");
                                row.RelativeItem().Text($"Status: {order.OrderStatus}");
                                row.RelativeItem().Text($"Payment Method: {order.PaymentMethod}");
                            });
                        });

                        /* ----------- Customer Info ----------- */
                        col.Item().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(10).Column(customerCol =>
                        {
                            customerCol.Item().Text("Customer Information").Bold().FontSize(14);
                            customerCol.Spacing(5);
                            customerCol.Item().Text($"Name: {order.User?.FullName ?? "Unknown"}");
                            customerCol.Item().Text($"Phone: {order.User?.PhoneNumber ?? "N/A"}");
                            customerCol.Item().Text($"Address: {order.UserAddress}");
                        });

                        /* ----------- Products Table ----------- */
                        col.Item().Column(tableCol =>
                        {
                            tableCol.Item().Text("Order Items").Bold().FontSize(14);
                            tableCol.Item().PaddingBottom(5); // مسافة تحت العنوان

                            tableCol.Item().Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(4); // Name
                                    cols.RelativeColumn(2); // Qty
                                    cols.RelativeColumn(2); // Price
                                    cols.RelativeColumn(2); // Total
                                });

                                table.Header(header =>
                                {
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Product").SemiBold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Qty").SemiBold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Price").SemiBold();
                                    header.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Total").SemiBold();
                                });

                                foreach (var p in order.Products)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5).Text(p.ArtBez);
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5).Text(p.Menge.ToString());
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5).Text($"{p.ApoVK:C}");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5).Text($"{(p.Menge * p.ApoVK):C}");
                                }
                            });
                        });

                        /* ----------- Total Amount ----------- */
                        col.Item().AlignRight().Background(Colors.Grey.Lighten5).Padding(10).Text(text =>
                        {
                            text.Span($"Total Amount: {order.TotalAmount:C}")
                                .Bold().FontSize(14).FontColor(Colors.Red.Medium);
                        });

                        /* ----------- Notes ----------- */
                        if (!string.IsNullOrWhiteSpace(order.Notes))
                        {
                            col.Item().Border(1).BorderColor(Colors.Grey.Lighten1).Padding(10).Column(notesCol =>
                            {
                                notesCol.Item().Text("Notes").Bold().FontSize(14);
                                notesCol.Item().Text(order.Notes);
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(text =>
                    {
                        text.Span("Page ");
                        text.CurrentPageNumber();
                        text.Span(" of ");
                        text.TotalPages();
                    });
                });
            })
            .GeneratePdf(pdfPath);

            return fileName;
        }
    }
}