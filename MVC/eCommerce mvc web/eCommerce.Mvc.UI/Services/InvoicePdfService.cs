using System.Globalization;
using eCommerce.Domain;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace eCommerce.Mvc.UI.Services;

/// <summary>Builds the invoice PDF with QuestPDF.</summary>
public class InvoicePdfService
{
    private static readonly CultureInfo Inr = CultureInfo.GetCultureInfo("en-IN");

    static InvoicePdfService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    // "Rs." instead of the rupee symbol: the default PDF font may not contain the symbol.
    private static string Money(decimal value) => "Rs. " + value.ToString("N2", Inr);

    public byte[] Generate(Order order)
    {
        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(x => x.FontSize(10).FontColor(Colors.Grey.Darken4));

                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("serein.").FontSize(26).Bold();
                        col.Item().Text("Comfortable, considered footwear").FontColor(Colors.Grey.Darken1);
                    });
                    row.ConstantItem(200).Column(col =>
                    {
                        col.Item().AlignRight().Text("INVOICE").FontSize(20).Bold();
                        col.Item().AlignRight().Text(order.InvoiceNumber).SemiBold();
                    });
                });

                page.Content().PaddingVertical(18).Column(col =>
                {
                    col.Spacing(16);

                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Billed to").SemiBold();
                            c.Item().Text(order.FullName);
                            c.Item().Text(order.Address);
                            c.Item().Text($"{order.City} - {order.PostalCode}");
                            c.Item().Text($"Phone: {order.Phone}");
                            c.Item().Text(order.Email);
                        });
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().AlignRight().Text($"Invoice date: {order.OrderDate:dd MMM yyyy}");
                            c.Item().AlignRight().Text($"Order no: #{order.OrderId}");
                            c.Item().AlignRight().Text($"Status: {order.Status}").SemiBold();
                            if (order.PaidOn.HasValue)
                                c.Item().AlignRight().Text($"Paid on: {order.PaidOn:dd MMM yyyy, hh:mm tt}");
                            if (!string.IsNullOrEmpty(order.RazorpayPaymentId))
                                c.Item().AlignRight().Text($"Payment id: {order.RazorpayPaymentId}");
                        });
                    });

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(c =>
                        {
                            c.RelativeColumn(5);
                            c.ConstantColumn(40);
                            c.RelativeColumn(2);
                            c.RelativeColumn(2);
                        });

                        table.Header(h =>
                        {
                            h.Cell().Element(HeaderCell).Text("Item");
                            h.Cell().Element(HeaderCell).AlignRight().Text("Qty");
                            h.Cell().Element(HeaderCell).AlignRight().Text("Price");
                            h.Cell().Element(HeaderCell).AlignRight().Text("Amount");
                        });

                        foreach (var item in order.Items)
                        {
                            table.Cell().Element(BodyCell).Text(item.ProductName);
                            table.Cell().Element(BodyCell).AlignRight().Text(item.Quantity.ToString());
                            table.Cell().Element(BodyCell).AlignRight().Text(Money(item.Price));
                            table.Cell().Element(BodyCell).AlignRight().Text(Money(item.LineTotal));
                        }
                    });

                    col.Item().AlignRight().Width(240).Column(c =>
                    {
                        c.Spacing(4);
                        c.Item().Row(r => { r.RelativeItem().Text("Subtotal (MRP)"); r.ConstantItem(110).AlignRight().Text(Money(order.Subtotal)); });
                        c.Item().Row(r => { r.RelativeItem().Text("Discount"); r.ConstantItem(110).AlignRight().Text("- " + Money(order.Discount)); });
                        c.Item().Row(r => { r.RelativeItem().Text("Delivery"); r.ConstantItem(110).AlignRight().Text("Free"); });
                        c.Item().BorderTop(1).PaddingTop(6).Row(r =>
                        {
                            r.RelativeItem().Text("Total paid").Bold();
                            r.ConstantItem(110).AlignRight().Text(Money(order.Total)).Bold();
                        });
                    });
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Thank you for shopping with Serein  |  Page ");
                    t.CurrentPageNumber();
                });
            });
        }).GeneratePdf();
    }

    private static IContainer HeaderCell(IContainer c) =>
        c.BorderBottom(1).BorderColor(Colors.Grey.Darken2).PaddingVertical(5).DefaultTextStyle(x => x.SemiBold());

    private static IContainer BodyCell(IContainer c) =>
        c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(6);
}
