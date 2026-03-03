using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;
using TripMeUp.Models;
using TripMeUp.ViewModels.Items;

namespace TripMeUp.Controllers;

[Authorize]
public class RentalCarsController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalCarsController(ApplicationDbContext db, UserManager<ApplicationUser> userManager)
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
    [Route("Trips/{tripId}/RentalCars/Create")]
    public async Task<IActionResult> Create(int tripId)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        return View(new RentalCarVM { TripId = tripId, PickupDate = DateTime.Today, DropoffDate = DateTime.Today.AddDays(3) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/RentalCars/Create")]
    public async Task<IActionResult> Create(int tripId, RentalCarVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; return View(model); }

        var userId = _userManager.GetUserId(User)!;
        _db.RentalCars.Add(new RentalCar
        {
            TripId = tripId,
            AddedById = userId,
            Company = model.Company,
            CarType = model.CarType,
            PickupLocation = model.PickupLocation,
            DropoffLocation = model.DropoffLocation,
            PickupDate = model.PickupDate,
            DropoffDate = model.DropoffDate,
            PricePerDay = model.PricePerDay,
            BookingReference = model.BookingReference,
            Notes = model.Notes
        });
        await _db.SaveChangesAsync();

        TempData["Success"] = "Rental car added.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpGet]
    [Route("Trips/{tripId}/RentalCars/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var car = await _db.RentalCars.FindAsync(id);
        if (car == null || car.TripId != tripId) return NotFound();

        return View(new RentalCarVM
        {
            TripId = tripId,
            RentalCarId = id,
            Company = car.Company,
            CarType = car.CarType,
            PickupLocation = car.PickupLocation,
            DropoffLocation = car.DropoffLocation,
            PickupDate = car.PickupDate,
            DropoffDate = car.DropoffDate,
            PricePerDay = car.PricePerDay,
            BookingReference = car.BookingReference,
            Notes = car.Notes
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/RentalCars/{id}/Edit")]
    public async Task<IActionResult> Edit(int tripId, int id, RentalCarVM model)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        if (!ModelState.IsValid) { model.TripId = tripId; model.RentalCarId = id; return View(model); }

        var car = await _db.RentalCars.FindAsync(id);
        if (car == null || car.TripId != tripId) return NotFound();

        car.Company = model.Company;
        car.CarType = model.CarType;
        car.PickupLocation = model.PickupLocation;
        car.DropoffLocation = model.DropoffLocation;
        car.PickupDate = model.PickupDate;
        car.DropoffDate = model.DropoffDate;
        car.PricePerDay = model.PricePerDay;
        car.BookingReference = model.BookingReference;
        car.Notes = model.Notes;
        await _db.SaveChangesAsync();

        TempData["Success"] = "Rental car updated.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }

    [HttpPost, ValidateAntiForgeryToken]
    [Route("Trips/{tripId}/RentalCars/{id}/Delete")]
    public async Task<IActionResult> Delete(int tripId, int id)
    {
        if (!await IsTripMember(tripId)) return Forbid();
        var car = await _db.RentalCars.FindAsync(id);
        if (car == null || car.TripId != tripId) return NotFound();

        _db.RentalCars.Remove(car);
        await _db.SaveChangesAsync();

        TempData["Success"] = "Rental car removed.";
        return RedirectToAction("Detail", "Trips", new { id = tripId });
    }
}
