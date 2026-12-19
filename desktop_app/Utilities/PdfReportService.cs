// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PersonalExpensesApp.Utilities;

/// <summary>Builds the "Personal Expense Management System" PDF report (uses the QuestPDF library).</summary>
public static class PdfReportService
{
    private const string Navy = "#0F172A";
    private const string Teal = "#4F46E5";
    private const string Green = "#16A34A";
    private const string Red = "#E11D48";
    private const string Muted = "#64748B";
    private const string Line = "#E2E8F0";
    private const string SoftBack = "#F1F5F9";

    /// <param name="toInclusive">Last day of the report (inclusive).</param>
    /// <summary>Creates the PDF on a background thread so the window never freezes.</summary>
    public static Task GenerateAsync(string filePath, User user, DateTime from, DateTime toInclusive,
        List<TransactionRecord> rows, decimal currentBalance, string typeFilter, string categoryFilter,
        decimal loansOwe = 0m, decimal loansOwed = 0m)
        => Task.Run(() => BuildDocument(filePath, user, from, toInclusive, rows, currentBalance, typeFilter, categoryFilter, loansOwe, loansOwed));

    private static void BuildDocument(string filePath, User user, DateTime from, DateTime toInclusive,
        List<TransactionRecord> rows, decimal currentBalance, string typeFilter, string categoryFilter,
        decimal loansOwe = 0m, decimal loansOwed = 0m)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        decimal income = rows.Where(t => t.Type == "Income").Sum(t => t.Amount);
        decimal expense = rows.Where(t => t.Type == "Expense").Sum(t => t.Amount);
        decimal savings = income - expense;
        bool singleMonth = from.Year == toInclusive.Year && from.Month == toInclusive.Month;
        string savingsLabel = singleMonth ? "Monthly Savings" : "Savings (period)";

        // month-by-month summary (oldest first)
        var months = rows.GroupBy(t => new DateTime(t.Date.Year, t.Date.Month, 1))
                         .OrderBy(g => g.Key)
                         .Select(g => new
                         {
                             Month = g.Key,
                             Income = g.Where(x => x.Type == "Income").Sum(x => x.Amount),
                             Expense = g.Where(x => x.Type == "Expense").Sum(x => x.Amount),
                             Count = g.Count()
                         }).ToList();

        var expenseCats = rows.Where(t => t.Type == "Expense").GroupBy(t => t.CategoryName)
                              .Select(g => new { Name = g.Key, Count = g.Count(), Total = g.Sum(x => x.Amount) })
                              .OrderByDescending(x => x.Total).ToList();
        var incomeCats = rows.Where(t => t.Type == "Income").GroupBy(t => t.CategoryName)
                             .Select(g => new { Name = g.Key, Count = g.Count(), Total = g.Sum(x => x.Amount) })
                             .OrderByDescending(x => x.Total).ToList();

        string reportEmail = string.IsNullOrWhiteSpace(EmailService.ReportEmail) ? user.Email : EmailService.ReportEmail;
        string period = $"{from:dd MMM yyyy} - {toInclusive:dd MMM yyyy}";
        string filters = $"{(typeFilter ?? "All types")}  |  {(categoryFilter ?? "All categories")}";

        Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(32);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(Navy));

                // ---------- header (repeats on every page) ----------
                page.Header().Column(col =>
                {
                    col.Item().Background(Navy).Padding(14).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("PERSONAL EXPENSE MANAGEMENT SYSTEM")
                                .FontSize(15).Bold().FontColor(Colors.White);
                            c.Item().PaddingTop(2).Text("Financial Report").FontSize(10).FontColor("#C7D2FE");
                        });
                        row.ConstantItem(150).AlignRight().AlignMiddle().Text($"Generated: {DateTime.Now:dd MMM yyyy}")
                            .FontSize(9).FontColor("#E0E7FF");
                    });
                    col.Item().Height(3).Background(Teal);
                });

                // ---------- content ----------
                page.Content().PaddingTop(12).Column(col =>
                {
                    col.Spacing(12);

                    // user block
                    col.Item().Background(SoftBack).Padding(10).Row(row =>
                    {
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().Text("Prepared by").FontSize(8).FontColor(Muted);
                            c.Item().Text(user.FullName).FontSize(12).Bold();
                            c.Item().Text("Email: " + reportEmail).FontSize(9.5f).FontColor(Muted);
                        });
                        row.RelativeItem().Column(c =>
                        {
                            c.Item().AlignRight().Text(singleMonth ? "Selected month" : "Selected period").FontSize(8).FontColor(Muted);
                            c.Item().AlignRight().Text(singleMonth ? from.ToString("MMMM yyyy", CultureInfo.CurrentCulture) : period).FontSize(12).Bold();
                            c.Item().AlignRight().Text(filters).FontSize(8.5f).FontColor(Muted);
                        });
                    });

                    // summary boxes
                    col.Item().Row(row =>
                    {
                        row.Spacing(8);
                        SummaryBox(row.RelativeItem(), "Total Income", Money(user, income), Green);
                        SummaryBox(row.RelativeItem(), "Total Expenses", Money(user, expense), Red);
                        SummaryBox(row.RelativeItem(), "Remaining Balance", Money(user, currentBalance), currentBalance >= 0 ? Navy : Red);
                        SummaryBox(row.RelativeItem(), savingsLabel, Money(user, savings), savings >= 0 ? Teal : Red);
                    });

                    if (loansOwe > 0m || loansOwed > 0m)
                        col.Item().Text($"Loans: you owe {Money(user, loansOwe)}  |  friends owe you {Money(user, loansOwed)}. The remaining balance includes these loan amounts.")
                            .FontSize(8.5f).FontColor(Muted);

                    // ----- transactions -----
                    col.Item().Text("Transactions").FontSize(12).Bold();
                    if (rows.Count == 0)
                    {
                        col.Item().Text("No transactions were found for this period.").FontColor(Muted);
                    }
                    else
                    {
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.ConstantColumn(62);   // date
                                c.RelativeColumn(2.2f); // category
                                c.RelativeColumn(3.2f); // description
                                c.RelativeColumn(2f);   // income
                                c.RelativeColumn(2f);   // expense
                            });

                            table.Header(h =>
                            {
                                h.Cell().Element(HeadCell).Text("Date");
                                h.Cell().Element(HeadCell).Text("Category");
                                h.Cell().Element(HeadCell).Text("Description");
                                h.Cell().Element(HeadCell).AlignRight().Text("Income");
                                h.Cell().Element(HeadCell).AlignRight().Text("Expense");
                            });

                            int i = 0;
                            foreach (var t in rows.OrderBy(x => x.Date).ThenBy(x => x.Id))
                            {
                                string bg = i++ % 2 == 0 ? "#FFFFFF" : "#F8FAFC";
                                table.Cell().Element(c => BodyCell(c, bg)).Text(t.Date.ToString("dd/MM/yyyy"));
                                table.Cell().Element(c => BodyCell(c, bg)).Text(t.CategoryName);
                                table.Cell().Element(c => BodyCell(c, bg)).Text(string.IsNullOrWhiteSpace(t.Note) ? "-" : t.Note);
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight()
                                    .Text(t.Type == "Income" ? Num(t.Amount) : "").FontColor(Green);
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight()
                                    .Text(t.Type == "Expense" ? Num(t.Amount) : "").FontColor(Red);
                            }

                            // totals row
                            table.Cell().ColumnSpan(3).Element(TotalCell).Text("TOTAL").Bold();
                            table.Cell().Element(TotalCell).AlignRight().Text(Num(income)).Bold().FontColor(Green);
                            table.Cell().Element(TotalCell).AlignRight().Text(Num(expense)).Bold().FontColor(Red);
                        });
                    }

                    // ----- monthly summary -----
                    if (months.Count > 0)
                    {
                        col.Item().PaddingTop(6).Text("Monthly Summary").FontSize(12).Bold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(c =>
                            {
                                c.RelativeColumn(2.4f);
                                c.RelativeColumn(1.2f);
                                c.RelativeColumn(2f);
                                c.RelativeColumn(2f);
                                c.RelativeColumn(2f);
                            });
                            table.Header(h =>
                            {
                                h.Cell().Element(HeadCell).Text("Month");
                                h.Cell().Element(HeadCell).AlignRight().Text("Entries");
                                h.Cell().Element(HeadCell).AlignRight().Text("Income");
                                h.Cell().Element(HeadCell).AlignRight().Text("Expenses");
                                h.Cell().Element(HeadCell).AlignRight().Text("Savings");
                            });
                            int i = 0;
                            foreach (var m in months)
                            {
                                string bg = i++ % 2 == 0 ? "#FFFFFF" : "#F8FAFC";
                                decimal net = m.Income - m.Expense;
                                table.Cell().Element(c => BodyCell(c, bg)).Text(m.Month.ToString("MMMM yyyy"));
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(m.Count.ToString());
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Num(m.Income)).FontColor(Green);
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Num(m.Expense)).FontColor(Red);
                                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Num(net)).FontColor(net >= 0 ? Teal : Red);
                            }
                        });
                    }

                    // ----- category breakdown -----
                    if (expenseCats.Count > 0)
                    {
                        col.Item().PaddingTop(6).Text("Expense Categories").FontSize(12).Bold();
                        CategoryTable(col.Item(), expenseCats.Select(c => (c.Name, c.Count, c.Total)).ToList(), expense, Red);
                    }
                    if (incomeCats.Count > 0)
                    {
                        col.Item().PaddingTop(6).Text("Income Sources").FontSize(12).Bold();
                        CategoryTable(col.Item(), incomeCats.Select(c => (c.Name, c.Count, c.Total)).ToList(), income, Green);
                    }

                    col.Item().PaddingTop(10).Text("This report was generated automatically from the data saved in the application database.")
                        .FontSize(8).FontColor(Muted);
                });

                // ---------- footer with page numbers ----------
                page.Footer().BorderTop(1).BorderColor(Line).PaddingTop(5).Row(row =>
                {
                    row.RelativeItem().Text($"Personal Expense Management System  |  Prepared by {user.FullName}").FontSize(8).FontColor(Muted);
                    row.RelativeItem().AlignRight().Text(t =>
                    {
                        t.DefaultTextStyle(x => x.FontSize(8).FontColor(Muted));
                        t.Span("Page ");
                        t.CurrentPageNumber();
                        t.Span(" of ");
                        t.TotalPages();
                    });
                });
            });
        }).WithMetadata(new DocumentMetadata
        {
            // taken from the signed-in user, nothing is hard-coded
            Title = "Personal Expense Management System - Financial Report",
            Author = user.FullName,
            Subject = "Report for " + period
        }).GeneratePdf(filePath);
    }

    // ---------- helpers ----------
    private static string Num(decimal v) => v.ToString("N2", CultureInfo.CurrentCulture);
    private static string Money(User u, decimal v) => $"{u.CurrencyLabel} {v.ToString("N2", CultureInfo.CurrentCulture)}";

    private static void SummaryBox(IContainer box, string title, string value, string color)
    {
        box.Border(1).BorderColor(Line).Padding(9).Column(c =>
        {
            c.Item().Text(title).FontSize(8).FontColor(Muted);
            c.Item().PaddingTop(2).Text(value).FontSize(11.5f).Bold().FontColor(color);
        });
    }

    private static IContainer HeadCell(IContainer c) =>
        c.Background(Navy).PaddingVertical(6).PaddingHorizontal(6).DefaultTextStyle(x => x.FontSize(9).Bold().FontColor(Colors.White));

    private static IContainer BodyCell(IContainer c, string background) =>
        c.Background(background).BorderBottom(1).BorderColor(Line).PaddingVertical(5).PaddingHorizontal(6);

    private static IContainer TotalCell(IContainer c) =>
        c.Background(SoftBack).BorderTop(1.5f).BorderColor(Navy).PaddingVertical(6).PaddingHorizontal(6);

    private static void CategoryTable(IContainer container, List<(string Name, int Count, decimal Total)> items, decimal grandTotal, string barColor)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(c =>
            {
                c.RelativeColumn(2.4f);   // name
                c.RelativeColumn(1f);     // entries
                c.RelativeColumn(2f);     // total
                c.RelativeColumn(1.2f);   // share
                c.RelativeColumn(3.2f);   // bar
            });
            table.Header(h =>
            {
                h.Cell().Element(HeadCell).Text("Category");
                h.Cell().Element(HeadCell).AlignRight().Text("Entries");
                h.Cell().Element(HeadCell).AlignRight().Text("Total");
                h.Cell().Element(HeadCell).AlignRight().Text("Share");
                h.Cell().Element(HeadCell).Text("");
            });
            int i = 0;
            foreach (var it in items)
            {
                string bg = i++ % 2 == 0 ? "#FFFFFF" : "#F8FAFC";
                decimal share = grandTotal > 0 ? it.Total / grandTotal * 100m : 0m;
                table.Cell().Element(c => BodyCell(c, bg)).Text(it.Name);
                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(it.Count.ToString());
                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text(Num(it.Total));
                table.Cell().Element(c => BodyCell(c, bg)).AlignRight().Text($"{share:0.#}%");
                table.Cell().Element(c => BodyCell(c, bg)).AlignMiddle().Row(r =>
                {
                    float w = (float)Math.Max(share, 1m);
                    r.RelativeItem(w).Height(7).Background(barColor);
                    if (share < 99m) r.RelativeItem(100f - w).Height(7);
                });
            }
        });
    }
}
