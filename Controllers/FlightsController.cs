using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.ViewModels.Items;

namespace TripMeUp.Controllers;

[Authorize]
public class FlightsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public FlightsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
    {
        _db = db;
        _userManager = userManager;
    }

    private async Task<bool> IsTripMember(int tripId)
    {
        var userId = _userManager.GetUserId(User)!;
        return await _db.TripMembers.AnyAsync(m => m.TripId == tripId && m.UserId == userId && m.InviteStatus == InviteStatus.Accepted)
            || await _db.Trips.AnyAsync(t => t.Id == tripId && t.OwnerId == userId);
    }

    [HttpGet]
    [Route("Trips/{tripId}/Flights/Create")]
    public async Task<IActionResult> Create(int tripId)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        return View(new FlightVM { TripId = tripId, DepartureTime = DateTime.Now, ArrivalTime = DateTime.Now.AddHours(2) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Flights/Create")]
    public async Task<IActionResult> Create(int tripId, FlightVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; return View(model); }

        var userId = _userManager.GetUserId(User)!;
        _db.Flights.Add(new Flight
        {
            TripId = tripId,
            AddedById = userId,
            Airline = model.Airline,
            FlightNumber = model.FlightNumber,
            DepartureAirport = model.DepartureAirport,
            ArrivalAirport = model.ArrivalAirport,
            DepartureTime = model.DepartureTime,
            ArrivalTime = model.ArrivalTime,
            Price = model.Price,
            BookingReference = model.BookingReference,
            Notes = model.Notes
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Flight added.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpGet]
    [Route("Trips/{tripId}/Flights/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var flight = await _db.Flights.FindAsync(id);
        if (flight == null || flight.TripId != tripId) return NotFound();

        return View(new FlightVM
        {
            TripId = tripId,
            FlightId = id,
            Airline = flight.Airline,
            FlightNumber = flight.FlightNumber,
            DepartureAirport = flight.DepartureAirport,
            ArrivalAirport = flight.ArrivalAirport,
            DepartureTime = flight.DepartureTime,
            ArrivalTime = flight.ArrivalTime,
            Price = flight.Price,
            BookingReference = flight.BookingReference,
            Notes = flight.Notes
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Flights/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id, FlightVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; model.FlightId = id; return View(model); }

        var flight = await _db.Flights.FindAsync(id);
        if (flight == null || flight.TripId != tripId) return NotFound();

        flight.Airline = model.Airline;
        flight.FlightNumber = model.FlightNumber;
        flight.DepartureAirport = model.DepartureAirport;
        flight.ArrivalAirport = model.ArrivalAirport;
        flight.DepartureTime = model.DepartureTime;
        flight.ArrivalTime = model.ArrivalTime;
        flight.Price = model.Price;
        flight.BookingReference = model.BookingReference;
        flight.Notes = model.Notes;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Flight updated.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/Flights/{id}/Delete")]
    public async Task<IActionResult> Delete(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var flight = await _db.Flights.FindAsync(id);
        if (flight == null || flight.TripId != tripId) return NotFound();

        _db.Flights.Remove(flight);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Flight removed.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }
}
