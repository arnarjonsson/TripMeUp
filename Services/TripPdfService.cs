using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TripMeUp.Models;

namespace TripMeUp.Services;

public interface ITripPdfService
{
    byte[] GenerateItinerary(Trip trip, decimal totalBudget, Dictionary<ExpenseCategory, decimal> budgetByCategory);
}

public class TripPdfService : ITripPdfService
{
    // Colors
    private static readonly string PrimaryColor = "#283593";
    private static readonly string AccentColor = "#3f51b5";
    private static readonly string LightGray = "#f5f5f5";
    private static readonly string MidGray = "#9e9e9e";
    private static readonly string TextDark = "#212121";
    private static readonly string TextMid = "#616161";

    public byte[] GenerateItinerary(Trip trip, decimal totalBudget, Dictionary<ExpenseCategory, decimal> budgetByCategory)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.5f, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontFamily("Arial").FontSize(10).FontColor(TextDark));

                page.Header().Element(ComposeHeader(trip));
                page.Content().PaddingTop(16).Column(col =>
                {
                    col.Spacing(14);

                    // Trip details row
                    col.Item().Element(ComposeTripDetails(trip, totalBudget));

                    // Members
                    var accepted = trip.Members.Where(m => m.InviteStatus == InviteStatus.Accepted).ToList();
                    if (accepted.Any())
                        col.Item().Element(ComposeMembersSection(accepted));

                    // Timeline
                    col.Item().Element(ComposeTimeline(trip));

                    // Flights
                    if (trip.Flights.Any())
                        col.Item().Element(ComposeSection(
                            "Flights", "#1976d2",
                            trip.Flights.OrderBy(f => f.DepartureTime).Select(f => new[]
                            {
                                $"{f.Airline} {f.FlightNumber}",
                                $"{f.DepartureAirport} → {f.ArrivalAirport}",
                                f.DepartureTime.ToString("MMM d, yyyy HH:mm"),
                                $"${f.Price:N2}" + (string.IsNullOrEmpty(f.BookingReference) ? "" : $"  |  Ref: {f.BookingReference}")
                            }).ToList(),
                            new[] { "Flight", "Route", "Departure", "Price / Ref" }
                        ));

                    // Hotels
                    if (trip.Hotels.Any())
                        col.Item().Element(ComposeSection(
                            "Hotels", "#00897b",
                            trip.Hotels.OrderBy(h => h.CheckInDate).Select(h => new[]
                            {
                                h.Name,
                                h.Address,
                                $"{h.CheckInDate:MMM d} – {h.CheckOutDate:MMM d, yyyy} ({h.TotalNights} nights)",
                                $"${h.TotalPrice:N2}" + (string.IsNullOrEmpty(h.RoomType) ? "" : $"  |  {h.RoomType}")
                            }).ToList(),
                            new[] { "Hotel", "Address", "Stay", "Total / Room" }
                        ));

                    // Activities
                    if (trip.Activities.Any())
                        col.Item().Element(ComposeSection(
                            "Activities", "#e53935",
                            trip.Activities.OrderBy(a => a.Date).Select(a => new[]
                            {
                                a.Name,
                                a.Location ?? "–",
                                a.Date.ToString("MMM d, yyyy"),
                                $"${a.Price:N2}"
                            }).ToList(),
                            new[] { "Activity", "Location", "Date", "Price" }
                        ));

                    // Rental Cars
                    if (trip.RentalCars.Any())
                        col.Item().Element(ComposeSection(
                            "Rental Cars", "#f57c00",
                            trip.RentalCars.OrderBy(c => c.PickupDate).Select(c => new[]
                            {
                                $"{c.Company} – {c.CarType}",
                                $"{c.PickupLocation} → {c.DropoffLocation}",
                                $"{c.PickupDate:MMM d} – {c.DropoffDate:MMM d, yyyy} ({c.TotalDays} days)",
                                $"${c.TotalPrice:N2}"
                            }).ToList(),
                            new[] { "Company / Car", "Route", "Period", "Total" }
                        ));

                    // Expenses
                    if (trip.Expenses.Any())
                        col.Item().Element(ComposeExpensesSection(trip.Expenses.OrderByDescending(e => e.Date).ToList()));

                    // Budget summary
                    if (budgetByCategory.Any())
                        col.Item().Element(ComposeBudgetSummary(budgetByCategory, totalBudget));
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("Generated by TripMeUp  ·  ").FontColor(MidGray).FontSize(8);
                    x.CurrentPageNumber().FontColor(MidGray).FontSize(8);
                    x.Span(" / ").FontColor(MidGray).FontSize(8);
                    x.TotalPages().FontColor(MidGray).FontSize(8);
                });
            });
        }).GeneratePdf();
    }

    private Action<IContainer> ComposeHeader(Trip trip)
    {
        return container =>
        {
            container.Background(PrimaryColor).Padding(20).Column(col =>
            {
                col.Item().Text(trip.Name).FontSize(22).FontColor(Colors.White).Bold();
                col.Item().PaddingTop(4).Row(row =>
                {
                    row.AutoItem().Text($"📍 {trip.Destination}").FontColor(Colors.White).FontSize(11);
                    row.ConstantItem(24);
                    row.AutoItem().Text($"📅 {trip.StartDate:MMM d} – {trip.EndDate:MMM d, yyyy}").FontColor(Colors.White).FontSize(11);
                    row.ConstantItem(24);
                    row.AutoItem().Text($"Status: {trip.Status}").FontColor(Colors.White).FontSize(11);
                });
                if (!string.IsNullOrEmpty(trip.Description))
                    col.Item().PaddingTop(8).Text(trip.Description).FontColor(Colors.White).FontSize(10).Italic();
            });
        };
    }

    private Action<IContainer> ComposeTripDetails(Trip trip, decimal totalBudget)
    {
        int nights = (int)(trip.EndDate - trip.StartDate).TotalDays;
        return container =>
        {
            container.Background(LightGray).Padding(12).Row(row =>
            {
                StatBox(row, "Duration", $"{nights} night{(nights != 1 ? "s" : "")}");
                row.ConstantItem(1).Background("#e0e0e0");
                StatBox(row, "Flights", trip.Flights.Count.ToString());
                row.ConstantItem(1).Background("#e0e0e0");
                StatBox(row, "Hotels", trip.Hotels.Count.ToString());
                row.ConstantItem(1).Background("#e0e0e0");
                StatBox(row, "Activities", trip.Activities.Count.ToString());
                row.ConstantItem(1).Background("#e0e0e0");
                StatBox(row, "Total Budget", $"${totalBudget:N2}");
            });
        };
    }

    private void StatBox(RowDescriptor row, string label, string value)
    {
        row.RelativeItem().PaddingHorizontal(8).Column(col =>
        {
            col.Item().Text(value).FontSize(14).Bold().FontColor(AccentColor).AlignCenter();
            col.Item().Text(label).FontSize(9).FontColor(MidGray).AlignCenter();
        });
    }

    private Action<IContainer> ComposeMembersSection(List<TripMember> members)
    {
        return container =>
        {
            container.Column(col =>
            {
                col.Item().Element(SectionHeader("Members", "#607d8b"));
                col.Item().PaddingTop(6).Row(row =>
                {
                    foreach (var m in members)
                    {
                        row.AutoItem().PaddingRight(8).Text($"{m.User.DisplayName} ({m.Role})").FontSize(9).FontColor(TextMid);
                    }
                });
            });
        };
    }

    private Action<IContainer> ComposeSection(string title, string color, List<string[]> rows, string[] headers)
    {
        return container =>
        {
            container.Column(col =>
            {
                col.Item().Element(SectionHeader(title, color));
                col.Item().PaddingTop(6).Table(table =>
                {
                    // Define columns evenly
                    table.ColumnsDefinition(columns =>
                    {
                        for (int i = 0; i < headers.Length; i++)
                            columns.RelativeColumn();
                    });

                    // Header row
                    foreach (var h in headers)
                    {
                        table.Header(header =>
                        {
                            foreach (var hdr in headers)
                                header.Cell().Background("#e8eaf6").Padding(6)
                                    .Text(hdr).FontSize(9).Bold().FontColor(AccentColor);
                        });
                        break;
                    }

                    // Data rows
                    bool alt = false;
                    foreach (var row in rows)
                    {
                        string bg = alt ? LightGray : "#ffffff";
                        foreach (var cell in row)
                        {
                            table.Cell().Background(bg).Padding(6)
                                .Text(cell).FontSize(9).FontColor(TextDark);
                        }
                        alt = !alt;
                    }
                });
            });
        };
    }

    private Action<IContainer> ComposeExpensesSection(List<Expense> expenses)
    {
        return container =>
        {
            container.Column(col =>
            {
                col.Item().Element(SectionHeader("Expenses", "#7b1fa2"));
                col.Item().PaddingTop(6).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3); // Title
                        columns.RelativeColumn(2); // Category
                        columns.RelativeColumn(2); // Paid by
                        columns.RelativeColumn(1); // Date
                        columns.RelativeColumn(1); // Amount
                    });

                    table.Header(header =>
                    {
                        foreach (var h in new[] { "Title", "Category", "Paid By", "Date", "Amount" })
                            header.Cell().Background("#f3e5f5").Padding(6)
                                .Text(h).FontSize(9).Bold().FontColor("#7b1fa2");
                    });

                    bool alt = false;
                    foreach (var e in expenses)
                    {
                        string bg = alt ? LightGray : "#ffffff";
                        table.Cell().Background(bg).Padding(6).Text(e.Title).FontSize(9);
                        table.Cell().Background(bg).Padding(6).Text(e.Category.ToString()).FontSize(9).FontColor(TextMid);
                        table.Cell().Background(bg).Padding(6).Text(e.PaidBy.DisplayName).FontSize(9);
                        table.Cell().Background(bg).Padding(6).Text(e.Date.ToString("MMM d")).FontSize(9).FontColor(TextMid);
                        table.Cell().Background(bg).Padding(6).Text($"${e.Amount:N2}").FontSize(9).Bold();
                        alt = !alt;
                    }
                });
            });
        };
    }

    private Action<IContainer> ComposeBudgetSummary(Dictionary<ExpenseCategory, decimal> byCategory, decimal total)
    {
        return container =>
        {
            container.Column(col =>
            {
                col.Item().Element(SectionHeader("Budget Summary", AccentColor));
                col.Item().PaddingTop(6).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        foreach (var h in new[] { "Category", "Amount", "%" })
                            header.Cell().Background("#e8eaf6").Padding(6)
                                .Text(h).FontSize(9).Bold().FontColor(AccentColor);
                    });

                    bool alt = false;
                    foreach (var kvp in byCategory.OrderByDescending(k => k.Value))
                    {
                        string bg = alt ? LightGray : "#ffffff";
                        var pct = total > 0 ? (int)(kvp.Value / total * 100) : 0;
                        table.Cell().Background(bg).Padding(6).Text(kvp.Key.ToString()).FontSize(9);
                        table.Cell().Background(bg).Padding(6).Text($"${kvp.Value:N2}").FontSize(9).Bold();
                        table.Cell().Background(bg).Padding(6).Text($"{pct}%").FontSize(9).FontColor(TextMid);
                        alt = !alt;
                    }

                    // Total row
                    table.Cell().Background("#e8eaf6").Padding(6).Text("Total").FontSize(10).Bold().FontColor(AccentColor);
                    table.Cell().Background("#e8eaf6").Padding(6).Text($"${total:N2}").FontSize(10).Bold().FontColor(AccentColor);
                    table.Cell().Background("#e8eaf6").Padding(6).Text("100%").FontSize(10).Bold().FontColor(AccentColor);
                });
            });
        };
    }

    private record TimelineItem(DateTime Date, string Color, string Title, string Sub);

    private List<TimelineItem> BuildTimeline(Trip trip)
    {
        var items = new List<TimelineItem>();

        foreach (var f in trip.Flights)
            items.Add(new(f.DepartureTime, "#1976d2",
                $"{f.Airline} {f.FlightNumber}",
                $"{f.DepartureAirport} → {f.ArrivalAirport}  ·  {f.DepartureTime:HH:mm}"));

        foreach (var h in trip.Hotels)
        {
            items.Add(new(h.CheckInDate, "#00897b", h.Name,
                $"Check in  ·  {h.TotalNights} night{(h.TotalNights != 1 ? "s" : "")}"));
            items.Add(new(h.CheckOutDate, "#546e7a", h.Name, "Check out"));
        }

        foreach (var a in trip.Activities)
            items.Add(new(a.Date, "#e53935", a.Name,
                string.IsNullOrEmpty(a.Location) ? "" : a.Location));

        foreach (var c in trip.RentalCars)
        {
            items.Add(new(c.PickupDate, "#f57c00",
                $"{c.Company} – {c.CarType}", $"Pickup  ·  {c.PickupLocation}"));
            items.Add(new(c.DropoffDate, "#9e9e9e",
                $"{c.Company} – {c.CarType}", $"Return  ·  {c.DropoffLocation}"));
        }

        return items.OrderBy(i => i.Date).ToList();
    }

    private Action<IContainer> ComposeTimeline(Trip trip)
    {
        var items = BuildTimeline(trip);
        var days = items.GroupBy(i => i.Date.Date).OrderBy(g => g.Key).ToList();

        return container =>
        {
            if (!days.Any()) return;

            container.Column(col =>
            {
                col.Item().Element(SectionHeader("Itinerary", AccentColor));
                col.Item().PaddingTop(8).Column(timelineCol =>
                {
                    timelineCol.Spacing(0);

                    foreach (var day in days)
                    {
                        // Day header
                        timelineCol.Item().PaddingTop(10).PaddingBottom(4).Row(row =>
                        {
                            row.AutoItem()
                                .Text(day.Key.ToString("ddd, MMM d").ToUpper())
                                .FontSize(8).Bold().FontColor(MidGray);
                        });

                        // Items for this day
                        foreach (var item in day)
                        {
                            timelineCol.Item().PaddingBottom(4).Row(row =>
                            {
                                // Colored left accent bar
                                row.ConstantItem(4).Background(item.Color);

                                // Content area
                                row.RelativeItem().Background(LightGray).Padding(7).Column(c =>
                                {
                                    c.Item().Text(item.Title).FontSize(9).Bold().FontColor(TextDark);
                                    if (!string.IsNullOrEmpty(item.Sub))
                                        c.Item().Text(item.Sub).FontSize(8).FontColor(TextMid);
                                });
                            });
                        }
                    }
                });
            });
        };
    }

    private Action<IContainer> SectionHeader(string title, string color)
    {
        return container =>
        {
            container.BorderBottom(2).BorderColor(color).PaddingBottom(4).Row(row =>
            {
                row.AutoItem().Text(title).FontSize(13).Bold().FontColor(color);
            });
        };
    }
}
