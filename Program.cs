using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=tripmeup.db"));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddScoped<IExpenseService, ExpenseService>();
builder.Services.AddScoped<ITripPdfService, TripPdfService>();
builder.Services.AddScoped<ISlugService, SlugService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Rewrite /{slug} → /Trips/{id} transparently (browser URL stays as /{slug})
app.Use(async (ctx, next) =>
{
    var path = ctx.Request.Path.Value ?? "";
    // Only act on single-segment paths like /tokyo-adventure
    if (path.Length > 1 && path.StartsWith('/') && !path[1..].Contains('/'))
    {
        var slug = path[1..];
        // Quick pre-check: slugs are lowercase alphanumeric + hyphens only
        if (System.Text.RegularExpressions.Regex.IsMatch(slug, @"^[a-z0-9][a-z0-9\-]*$"))
        {
            var db = ctx.RequestServices.GetRequiredService<ApplicationDbContext>();
            var trip = await db.Trips
                .Where(t => t.Slug == slug)
                .Select(t => new { t.Id })
                .FirstOrDefaultAsync();
            if (trip != null)
                ctx.Request.Path = $"/Trips/{trip.Id}";
        }
    }
    await next(ctx);
});

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();

    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Seed admin user
    ApplicationUser? admin = await userManager.FindByEmailAsync("admin@tripmeup.com");
    if (admin == null)
    {
        admin = new ApplicationUser
        {
            UserName = "admin@tripmeup.com",
            Email = "admin@tripmeup.com",
            DisplayName = "Admin",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };
        await userManager.CreateAsync(admin, "Admin123!");
    }

    // Seed second user
    ApplicationUser? jamie = await userManager.FindByEmailAsync("jamie@tripmeup.com");
    if (jamie == null)
    {
        jamie = new ApplicationUser
        {
            UserName = "jamie@tripmeup.com",
            Email = "jamie@tripmeup.com",
            DisplayName = "Jamie Rivera",
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow
        };
        await userManager.CreateAsync(jamie, "User123!");
    }

    if (!await db.Trips.AnyAsync())
    {
        await SeedTrips(db, admin, jamie);
    }
}

static async Task SeedTrips(ApplicationDbContext db, ApplicationUser admin, ApplicationUser jamie)
{
    // ── Trip 1: Tokyo Adventure (completed, ~10 months ago) — admin only ──────
    var t1Start = DateTime.UtcNow.AddDays(-320);
    var t1End   = DateTime.UtcNow.AddDays(-306);
    var tokyo = new Trip
    {
        Name = "Tokyo Adventure", Slug = "tokyo-adventure", Destination = "Tokyo, Japan",
        Description = "Two weeks exploring Tokyo, Kyoto, and Osaka. Cherry blossom season!",
        StartDate = t1Start, EndDate = t1End, OwnerId = admin.Id,
        Status = TripStatus.Completed, CoverColor = "from-rose-500 to-pink-600",
        CreatedAt = DateTime.UtcNow.AddDays(-365)
    };
    db.Trips.Add(tokyo); await db.SaveChangesAsync();
    db.TripMembers.Add(new TripMember { TripId = tokyo.Id, UserId = admin.Id, Role = MemberRole.Owner, InviteStatus = InviteStatus.Accepted });

    db.Flights.AddRange(
        new Flight { TripId = tokyo.Id, AddedById = admin.Id, Airline = "ANA", FlightNumber = "NH007",
            DepartureAirport = "JFK", ArrivalAirport = "NRT",
            DepartureTime = t1Start, ArrivalTime = t1Start.AddHours(14), Price = 920.00m, BookingReference = "ANAJFK9" },
        new Flight { TripId = tokyo.Id, AddedById = admin.Id, Airline = "ANA", FlightNumber = "NH008",
            DepartureAirport = "NRT", ArrivalAirport = "JFK",
            DepartureTime = t1End, ArrivalTime = t1End.AddHours(13), Price = 920.00m, BookingReference = "ANAJFK9" }
    );
    db.Hotels.AddRange(
        new Hotel { TripId = tokyo.Id, AddedById = admin.Id, Name = "Park Hyatt Tokyo", Address = "3-7-1-2 Nishi-Shinjuku, Tokyo",
            CheckInDate = t1Start.AddDays(1), CheckOutDate = t1Start.AddDays(8), RoomType = "Park Deluxe Twin",
            PricePerNight = 340.00m, BookingReference = "PHT-88213" },
        new Hotel { TripId = tokyo.Id, AddedById = admin.Id, Name = "Sawanoya Ryokan", Address = "2-3-11 Yanaka, Taito-ku, Kyoto",
            CheckInDate = t1Start.AddDays(8), CheckOutDate = t1Start.AddDays(11), RoomType = "Traditional Tatami Room",
            PricePerNight = 95.00m, BookingReference = "SAWA-441" }
    );
    db.Activities.AddRange(
        new Activity { TripId = tokyo.Id, AddedById = admin.Id, Name = "teamLab Borderless",
            Location = "Odaiba, Tokyo", Date = t1Start.AddDays(2),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), Price = 32.00m, BookingReference = "TLB-20241" },
        new Activity { TripId = tokyo.Id, AddedById = admin.Id, Name = "Arashiyama Bamboo Grove & Monkey Park",
            Location = "Arashiyama, Kyoto", Date = t1Start.AddDays(9),
            StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(15, 0, 0), Price = 18.00m },
        new Activity { TripId = tokyo.Id, AddedById = admin.Id, Name = "Fushimi Inari Shrine Hike",
            Location = "Fushimi, Kyoto", Date = t1Start.AddDays(10),
            StartTime = new TimeSpan(7, 0, 0), EndTime = new TimeSpan(11, 0, 0), Price = 0.00m },
        new Activity { TripId = tokyo.Id, AddedById = admin.Id, Name = "Osaka Dotonbori Food Walk",
            Location = "Dotonbori, Osaka", Date = t1Start.AddDays(12),
            StartTime = new TimeSpan(18, 0, 0), EndTime = new TimeSpan(22, 0, 0), Price = 45.00m }
    );
    await SeedExpenses(db, admin, tokyo, new[]
    {
        ("Return Flights (ANA)", 1840.00m, ExpenseCategory.Flight, SplitType.Equal),
        ("Park Hyatt Tokyo — 7 nights", 980.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Sawanoya Ryokan — 3 nights", 285.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("JR Rail Pass (14-day)", 310.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("teamLab Borderless tickets", 64.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("Osaka street food tour", 120.00m, ExpenseCategory.Food, SplitType.Equal),
        ("Convenience store snacks & drinks", 55.00m, ExpenseCategory.Food, SplitType.Equal),
    });

    // ── Trip 2: Barcelona Long Weekend (completed, ~6 months ago) — admin only ─
    var t2Start = DateTime.UtcNow.AddDays(-180);
    var t2End   = DateTime.UtcNow.AddDays(-176);
    var bcn = new Trip
    {
        Name = "Barcelona Long Weekend", Slug = "barcelona-long-weekend", Destination = "Barcelona, Spain",
        Description = "Sun, Gaudí, and tapas. A quick escape to Catalonia.",
        StartDate = t2Start, EndDate = t2End, OwnerId = admin.Id,
        Status = TripStatus.Completed, CoverColor = "from-amber-500 to-orange-600",
        CreatedAt = DateTime.UtcNow.AddDays(-210)
    };
    db.Trips.Add(bcn); await db.SaveChangesAsync();
    db.TripMembers.Add(new TripMember { TripId = bcn.Id, UserId = admin.Id, Role = MemberRole.Owner, InviteStatus = InviteStatus.Accepted });

    db.Flights.AddRange(
        new Flight { TripId = bcn.Id, AddedById = admin.Id, Airline = "Vueling", FlightNumber = "VY8340",
            DepartureAirport = "LHR", ArrivalAirport = "BCN",
            DepartureTime = t2Start.AddHours(7), ArrivalTime = t2Start.AddHours(10).AddMinutes(30), Price = 210.00m, BookingReference = "VY-BCN441" },
        new Flight { TripId = bcn.Id, AddedById = admin.Id, Airline = "Vueling", FlightNumber = "VY8341",
            DepartureAirport = "BCN", ArrivalAirport = "LHR",
            DepartureTime = t2End.AddHours(19), ArrivalTime = t2End.AddHours(21).AddMinutes(15), Price = 210.00m, BookingReference = "VY-BCN441" }
    );
    db.Hotels.Add(
        new Hotel { TripId = bcn.Id, AddedById = admin.Id, Name = "Airbnb — Eixample Apartment", Address = "Carrer de Mallorca, Barcelona",
            CheckInDate = t2Start, CheckOutDate = t2End, RoomType = "Entire apartment",
            PricePerNight = 90.00m, BookingReference = "AIRBNB-9823X" }
    );
    db.Activities.AddRange(
        new Activity { TripId = bcn.Id, AddedById = admin.Id, Name = "Sagrada Família Guided Tour",
            Location = "Carrer de Mallorca 401, Barcelona", Date = t2Start.AddDays(1),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(12, 0, 0), Price = 29.00m, BookingReference = "SF-BCN-220" },
        new Activity { TripId = bcn.Id, AddedById = admin.Id, Name = "Park Güell & Casa Batlló",
            Location = "Gràcia, Barcelona", Date = t2Start.AddDays(2),
            StartTime = new TimeSpan(9, 30, 0), EndTime = new TimeSpan(13, 0, 0), Price = 35.00m },
        new Activity { TripId = bcn.Id, AddedById = admin.Id, Name = "Barceloneta Beach afternoon",
            Location = "Barceloneta, Barcelona", Date = t2Start.AddDays(2),
            StartTime = new TimeSpan(15, 0, 0), Price = 0.00m }
    );
    db.RentalCars.Add(
        new RentalCar { TripId = bcn.Id, AddedById = admin.Id, Company = "Cool Riders BCN", CarType = "Vespa 125cc Scooter",
            PickupLocation = "Barceloneta Beach", DropoffLocation = "Barceloneta Beach",
            PickupDate = t2Start.AddDays(1), DropoffDate = t2Start.AddDays(2), PricePerDay = 40.00m, BookingReference = "CR-VSP-88" }
    );
    await SeedExpenses(db, admin, bcn, new[]
    {
        ("Flights LHR–BCN return", 420.00m, ExpenseCategory.Flight, SplitType.Equal),
        ("Airbnb Eixample — 4 nights", 360.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Sagrada Família tour tickets", 58.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("Park Güell & Casa Batlló entry", 70.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("Tapas dinner — Las Ramblas", 95.00m, ExpenseCategory.Food, SplitType.Custom),
        ("Vespa scooter rental", 80.00m, ExpenseCategory.RentalCar, SplitType.Equal),
        ("Mercat de la Boqueria lunch", 38.00m, ExpenseCategory.Food, SplitType.Equal),
    });

    // ── Trip 3: NYC Friends Reunion (completed) — admin + jamie ──────────────
    var t3Start = DateTime.UtcNow.AddDays(-45);
    var t3End   = DateTime.UtcNow.AddDays(-40);
    var nyc = new Trip
    {
        Name = "NYC Friends Reunion", Slug = "nyc-friends-reunion", Destination = "New York City, USA",
        Description = "Catching up with the old crew — Broadway, bagels, and Central Park.",
        StartDate = t3Start, EndDate = t3End, OwnerId = admin.Id,
        Status = TripStatus.Completed, CoverColor = "from-sky-500 to-blue-600",
        CreatedAt = DateTime.UtcNow.AddDays(-70)
    };
    db.Trips.Add(nyc); await db.SaveChangesAsync();
    db.TripMembers.AddRange(
        new TripMember { TripId = nyc.Id, UserId = admin.Id, Role = MemberRole.Owner, InviteStatus = InviteStatus.Accepted },
        new TripMember { TripId = nyc.Id, UserId = jamie.Id, Role = MemberRole.Member, InviteStatus = InviteStatus.Accepted, RespondedAt = t3Start.AddDays(-5) }
    );

    db.Flights.AddRange(
        new Flight { TripId = nyc.Id, AddedById = admin.Id, Airline = "Delta", FlightNumber = "DL401",
            DepartureAirport = "BOS", ArrivalAirport = "JFK",
            DepartureTime = t3Start.AddHours(8), ArrivalTime = t3Start.AddHours(9).AddMinutes(15), Price = 190.00m, BookingReference = "DL-JFK5521" },
        new Flight { TripId = nyc.Id, AddedById = admin.Id, Airline = "Delta", FlightNumber = "DL408",
            DepartureAirport = "JFK", ArrivalAirport = "BOS",
            DepartureTime = t3End.AddHours(20), ArrivalTime = t3End.AddHours(21).AddMinutes(20), Price = 190.00m, BookingReference = "DL-JFK5521" }
    );
    db.Hotels.Add(
        new Hotel { TripId = nyc.Id, AddedById = admin.Id, Name = "Marriott Marquis Times Square", Address = "1535 Broadway, New York, NY 10036",
            CheckInDate = t3Start, CheckOutDate = t3End, RoomType = "City View King",
            PricePerNight = 220.00m, BookingReference = "MM-NYC-7823" }
    );
    db.Activities.AddRange(
        new Activity { TripId = nyc.Id, AddedById = admin.Id, Name = "Hamilton — Richard Rodgers Theatre",
            Location = "226 W 46th St, New York", Date = t3Start.AddDays(1),
            StartTime = new TimeSpan(19, 30, 0), EndTime = new TimeSpan(22, 30, 0), Price = 170.00m, BookingReference = "HAM-RRT-991" },
        new Activity { TripId = nyc.Id, AddedById = admin.Id, Name = "High Line + Chelsea Market walk",
            Location = "High Line, New York", Date = t3Start.AddDays(2),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), Price = 0.00m },
        new Activity { TripId = nyc.Id, AddedById = admin.Id, Name = "Brooklyn Food Crawl",
            Location = "DUMBO, Brooklyn", Date = t3Start.AddDays(3),
            StartTime = new TimeSpan(12, 0, 0), EndTime = new TimeSpan(17, 0, 0), Price = 75.00m }
    );
    // Admin paid: flights, hotel, food crawl, cabs — split with jamie (all settled)
    await SeedExpenses(db, admin, nyc, new[]
    {
        ("Delta flights BOS–JFK return", 380.00m, ExpenseCategory.Flight, SplitType.Equal),
        ("Marriott Marquis — 5 nights", 1100.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Brooklyn food crawl", 145.00m, ExpenseCategory.Food, SplitType.Equal),
        ("Yellow cab & Uber rides", 55.00m, ExpenseCategory.Other, SplitType.Equal),
    }, new[] { admin, jamie });
    // Jamie paid: Broadway tickets, brunch — split with admin (all settled)
    await SeedExpenses(db, jamie, nyc, new[]
    {
        ("Hamilton tickets", 340.00m, ExpenseCategory.Activity, SplitType.Custom),
        ("Brunch at Balthazar", 88.00m, ExpenseCategory.Food, SplitType.Equal),
    }, new[] { admin, jamie });

    // ── Trip 4: Amalfi Coast Road Trip (planning, +60 days) — admin + jamie ──
    var t4Start = DateTime.UtcNow.AddDays(60);
    var t4End   = DateTime.UtcNow.AddDays(70);
    var amalfi = new Trip
    {
        Name = "Amalfi Coast Road Trip", Slug = "amalfi-coast-road-trip", Destination = "Amalfi Coast, Italy",
        Description = "Driving the SS163 from Sorrento to Salerno. Limoncello mandatory.",
        StartDate = t4Start, EndDate = t4End, OwnerId = admin.Id,
        Status = TripStatus.Planning, CoverColor = "from-emerald-500 to-teal-600",
        CreatedAt = DateTime.UtcNow.AddDays(-14)
    };
    db.Trips.Add(amalfi); await db.SaveChangesAsync();
    db.TripMembers.AddRange(
        new TripMember { TripId = amalfi.Id, UserId = admin.Id, Role = MemberRole.Owner, InviteStatus = InviteStatus.Accepted },
        new TripMember { TripId = amalfi.Id, UserId = jamie.Id, Role = MemberRole.Member, InviteStatus = InviteStatus.Accepted, RespondedAt = DateTime.UtcNow.AddDays(-10) }
    );

    db.Flights.AddRange(
        new Flight { TripId = amalfi.Id, AddedById = admin.Id, Airline = "ITA Airways", FlightNumber = "AZ610",
            DepartureAirport = "JFK", ArrivalAirport = "NAP",
            DepartureTime = t4Start, ArrivalTime = t4Start.AddHours(11), Price = 680.00m, BookingReference = "AZ-NAP-3310" },
        new Flight { TripId = amalfi.Id, AddedById = admin.Id, Airline = "ITA Airways", FlightNumber = "AZ611",
            DepartureAirport = "NAP", ArrivalAirport = "JFK",
            DepartureTime = t4End, ArrivalTime = t4End.AddHours(12), Price = 680.00m, BookingReference = "AZ-NAP-3310" }
    );
    db.Hotels.AddRange(
        new Hotel { TripId = amalfi.Id, AddedById = admin.Id, Name = "Le Sirenuse", Address = "Via Cristoforo Colombo 30, Positano",
            CheckInDate = t4Start.AddDays(1), CheckOutDate = t4Start.AddDays(6), RoomType = "Superior Sea View",
            PricePerNight = 480.00m, BookingReference = "LS-POS-112" },
        new Hotel { TripId = amalfi.Id, AddedById = admin.Id, Name = "Palazzo Avino", Address = "Via San Giovanni del Toro 28, Ravello",
            CheckInDate = t4Start.AddDays(6), CheckOutDate = t4Start.AddDays(9), RoomType = "Deluxe Garden View",
            PricePerNight = 320.00m, BookingReference = "PA-RAV-558" }
    );
    db.Activities.AddRange(
        new Activity { TripId = amalfi.Id, AddedById = admin.Id, Name = "Private Boat Tour — Amalfi & Grotto",
            Location = "Amalfi Marina", Date = t4Start.AddDays(2),
            StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(16, 0, 0), Price = 280.00m, BookingReference = "BOAT-AML-77" },
        new Activity { TripId = amalfi.Id, AddedById = admin.Id, Name = "Sorrento Cooking Class — Pasta & Limoncello",
            Location = "Sorrento old town", Date = t4Start.AddDays(4),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), Price = 95.00m, BookingReference = "COOK-SOR-4" },
        new Activity { TripId = amalfi.Id, AddedById = admin.Id, Name = "Path of the Gods Hike",
            Location = "Bomerano to Positano trail", Date = t4Start.AddDays(7),
            StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(13, 0, 0), Price = 0.00m }
    );
    db.RentalCars.Add(
        new RentalCar { TripId = amalfi.Id, AddedById = admin.Id, Company = "Hertz Naples", CarType = "Alfa Romeo Giulia",
            PickupLocation = "Naples Airport (NAP)", DropoffLocation = "Naples Airport (NAP)",
            PickupDate = t4Start.AddDays(1), DropoffDate = t4Start.AddDays(9), PricePerDay = 85.00m, BookingReference = "HERTZ-NAP-C91" }
    );
    // Admin paid everything — jamie owes half of each
    await SeedExpenses(db, admin, amalfi, new[]
    {
        ("ITA Airways flights JFK–NAP return", 1360.00m, ExpenseCategory.Flight, SplitType.Equal),
        ("Le Sirenuse, Positano — 5 nights", 2400.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Palazzo Avino, Ravello — 3 nights", 960.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Alfa Romeo Giulia — 8 days", 680.00m, ExpenseCategory.RentalCar, SplitType.Equal),
        ("Private boat tour", 280.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("Cooking class — pasta & limoncello", 95.00m, ExpenseCategory.Activity, SplitType.Equal),
    }, new[] { admin, jamie });

    // ── Trip 5: Iceland Northern Lights (planning, +155 days) — admin + jamie (pending) ─
    var t5Start = DateTime.UtcNow.AddDays(155);
    var t5End   = DateTime.UtcNow.AddDays(163);
    var iceland = new Trip
    {
        Name = "Iceland Northern Lights", Slug = "iceland-northern-lights", Destination = "Reykjavik, Iceland",
        Description = "Chasing the aurora borealis. Golden Circle, Blue Lagoon, and glaciers.",
        StartDate = t5Start, EndDate = t5End, OwnerId = admin.Id,
        Status = TripStatus.Planning, CoverColor = "from-purple-500 to-fuchsia-600",
        CreatedAt = DateTime.UtcNow.AddDays(-3)
    };
    db.Trips.Add(iceland); await db.SaveChangesAsync();
    db.TripMembers.AddRange(
        new TripMember { TripId = iceland.Id, UserId = admin.Id, Role = MemberRole.Owner, InviteStatus = InviteStatus.Accepted },
        new TripMember { TripId = iceland.Id, UserId = jamie.Id, Role = MemberRole.Member, InviteStatus = InviteStatus.Pending }
    );

    db.Flights.AddRange(
        new Flight { TripId = iceland.Id, AddedById = admin.Id, Airline = "Icelandair", FlightNumber = "FI614",
            DepartureAirport = "JFK", ArrivalAirport = "KEF",
            DepartureTime = t5Start.AddHours(22), ArrivalTime = t5Start.AddHours(30), Price = 620.00m, BookingReference = "FI-KEF-8823" },
        new Flight { TripId = iceland.Id, AddedById = admin.Id, Airline = "Icelandair", FlightNumber = "FI615",
            DepartureAirport = "KEF", ArrivalAirport = "JFK",
            DepartureTime = t5End.AddHours(15), ArrivalTime = t5End.AddHours(23), Price = 620.00m, BookingReference = "FI-KEF-8823" }
    );
    db.Hotels.AddRange(
        new Hotel { TripId = iceland.Id, AddedById = admin.Id, Name = "Centerhotel Midgardur", Address = "Þingholtsstræti 1, Reykjavik",
            CheckInDate = t5Start.AddDays(1), CheckOutDate = t5Start.AddDays(5), RoomType = "Standard Double",
            PricePerNight = 185.00m, BookingReference = "CHM-REK-2241" },
        new Hotel { TripId = iceland.Id, AddedById = admin.Id, Name = "Northern Lights Inn", Address = "Grindavík, Iceland",
            CheckInDate = t5Start.AddDays(5), CheckOutDate = t5End, RoomType = "Aurora Cabin",
            PricePerNight = 220.00m, BookingReference = "NLI-GRIN-77" }
    );
    db.Activities.AddRange(
        new Activity { TripId = iceland.Id, AddedById = admin.Id, Name = "Blue Lagoon — Premium Entry",
            Location = "Grindavík, Iceland", Date = t5Start.AddDays(2),
            StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(14, 0, 0), Price = 110.00m, BookingReference = "BL-PREM-6612" },
        new Activity { TripId = iceland.Id, AddedById = admin.Id, Name = "Golden Circle Full-Day Tour",
            Location = "Þingvellir / Geysir / Gullfoss", Date = t5Start.AddDays(3),
            StartTime = new TimeSpan(8, 0, 0), EndTime = new TimeSpan(19, 0, 0), Price = 89.00m, BookingReference = "GC-TOUR-334" },
        new Activity { TripId = iceland.Id, AddedById = admin.Id, Name = "Sólheimajökull Glacier Hike",
            Location = "Sólheimajökull, South Iceland", Date = t5Start.AddDays(6),
            StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(14, 0, 0), Price = 79.00m, BookingReference = "GLAC-HIK-19" },
        new Activity { TripId = iceland.Id, AddedById = admin.Id, Name = "Northern Lights Boat Tour",
            Location = "Reykjavik Old Harbour", Date = t5Start.AddDays(4),
            StartTime = new TimeSpan(21, 0, 0), EndTime = new TimeSpan(23, 30, 0), Price = 65.00m, BookingReference = "NL-BOAT-09" }
    );
    db.RentalCars.Add(
        new RentalCar { TripId = iceland.Id, AddedById = admin.Id, Company = "Europcar Iceland", CarType = "Land Rover Defender 4WD",
            PickupLocation = "Keflavik Airport (KEF)", DropoffLocation = "Keflavik Airport (KEF)",
            PickupDate = t5Start.AddDays(1), DropoffDate = t5End, PricePerDay = 145.00m, BookingReference = "EU-ICE-LRD7" }
    );
    await SeedExpenses(db, admin, iceland, new[]
    {
        ("Icelandair flights JFK–KEF return", 1240.00m, ExpenseCategory.Flight, SplitType.Equal),
        ("Centerhotel Midgardur — 4 nights", 740.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Northern Lights Inn — 3 nights", 660.00m, ExpenseCategory.Hotel, SplitType.Equal),
        ("Land Rover Defender — 7 days", 1015.00m, ExpenseCategory.RentalCar, SplitType.Equal),
        ("Blue Lagoon premium entry", 110.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("Golden Circle full-day tour", 89.00m, ExpenseCategory.Activity, SplitType.Equal),
        ("Glacier hike & Northern Lights boat", 144.00m, ExpenseCategory.Activity, SplitType.Equal),
    }, new[] { admin, jamie });

    await db.SaveChangesAsync();
}

static async Task SeedExpenses(ApplicationDbContext db, ApplicationUser payer, Trip trip,
    IEnumerable<(string title, decimal amount, ExpenseCategory cat, SplitType split)> items,
    IEnumerable<ApplicationUser>? members = null)
{
    var memberList = members?.ToList() ?? new List<ApplicationUser> { payer };
    var tripDays = Math.Max(1, (trip.EndDate - trip.StartDate).Days);
    foreach (var (title, amount, cat, splitType) in items)
    {
        var expense = new Expense
        {
            TripId = trip.Id, Title = title, Amount = amount, Currency = "USD",
            Category = cat, PaidById = payer.Id,
            Date = trip.StartDate.AddDays(Random.Shared.Next(0, tripDays)),
            SplitType = splitType, CreatedAt = DateTime.UtcNow
        };
        db.Expenses.Add(expense);
        await db.SaveChangesAsync();

        var perPerson = Math.Round(amount / memberList.Count, 2);
        var remainder = amount - perPerson * memberList.Count;
        for (int i = 0; i < memberList.Count; i++)
        {
            var member = memberList[i];
            var share = perPerson + (i == 0 ? remainder : 0m);
            var isSettled = trip.Status == TripStatus.Completed || member.Id == payer.Id;
            db.ExpenseSplits.Add(new ExpenseSplit
            {
                ExpenseId = expense.Id, UserId = member.Id, Amount = share,
                IsPaid = isSettled,
                PaidAt = isSettled ? trip.EndDate : null
            });
        }
        await db.SaveChangesAsync();
    }
}

app.Run();
