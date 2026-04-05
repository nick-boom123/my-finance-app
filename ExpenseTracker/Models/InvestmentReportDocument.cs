using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ExpenseTracker.Models
{
    public class InvestmentReportDocument : IDocument
    {
        public List<dynamic> ReportData { get; }
        public byte[] ChartImage { get; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string IndustrySubtitle { get; set; }

        public InvestmentReportDocument(List<dynamic> data, byte[] chartImage, string name, string email, string industry)
        {
            ReportData = data;
            ChartImage = chartImage;
            UserName = name;
            UserEmail = email;
            IndustrySubtitle = industry;
        }

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(1, Unit.Centimetre);

                // Header Row
                page.Header().Row(row =>
                {
                    row.RelativeItem().Column(col =>
                    {
                        col.Item().Text("Investment Report").FontSize(20).SemiBold().FontColor(Colors.Blue.Medium);
                        col.Item().Text($"Filter: {IndustrySubtitle}").FontSize(11).Italic().FontColor(Colors.Grey.Medium);
                    });

                    row.RelativeItem().AlignRight().Column(col =>
                    {
                        col.Item().Text(UserName).FontSize(12).SemiBold();
                        col.Item().Text(UserEmail).FontSize(10).FontColor(Colors.Grey.Darken2);
                        col.Item().Text(DateTime.Now.ToString("dd MMM yyyy")).FontSize(10);
                    });
                });

                page.Content().PaddingVertical(10).Column(column =>
                {
                    // Table Section
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(30);
                            columns.RelativeColumn(3);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(HeaderStyle).Text("#");
                            header.Cell().Element(HeaderStyle).Text("Investor");
                            header.Cell().Element(HeaderStyle).Text("Industry");
                            header.Cell().Element(HeaderStyle).AlignRight().Text("Amount");

                            static IContainer HeaderStyle(IContainer container) =>
                                container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1);
                        });

                        decimal totalAmount = 0;
                        int index = 1;

                        foreach (var item in ReportData)
                        {
                            string name = item.Name?.ToString() ?? "N/A";
                            string industry = item.Industry?.ToString() ?? "N/A";
                            decimal amount = 0;
                            decimal.TryParse(item.Amount?.ToString(), out amount);
                            totalAmount += amount;

                            table.Cell().Element(DataStyle).Text(index++.ToString());
                            table.Cell().Element(DataStyle).Text(name);
                            table.Cell().Element(DataStyle).Text(industry);
                            table.Cell().Element(DataStyle).AlignRight().Text($"₹{amount:N2}");

                            static IContainer DataStyle(IContainer container) =>
                                container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(5);
                        }

                        table.Footer(footer =>
                        {
                            footer.Cell().ColumnSpan(3).PaddingVertical(5).AlignRight().Text("Grand Total:").SemiBold();
                            footer.Cell().PaddingVertical(5).AlignRight().Text($"₹{totalAmount:N2}").SemiBold().FontColor(Colors.Blue.Medium);
                        });
                    });

                    // Chart Section (at bottom)
                    if (ChartImage != null)
                    {
                        column.Item().PaddingTop(30).AlignCenter().MaxWidth(400).Image(ChartImage);
                    }
                });

                page.Footer().AlignCenter().Text(x => { x.Span("Page "); x.CurrentPageNumber(); });
            });
        }
    }
}