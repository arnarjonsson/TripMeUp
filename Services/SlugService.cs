using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using TripMeUp.Data;

namespace TripMeUp.Services;

public class SlugService : ISlugService
{
    private readonly ApplicationDbContext _db;

    public SlugService(ApplicationDbContext db) => _db = db;

    public async Task<string> GenerateAsync(string name, int? excludeTripId = null)
    {
        var baseSlug = Slugify(name);
        var slug = baseSlug;
        var counter = 2;

        while (await _db.Trips.AnyAsync(t =>
            t.Slug == slug && (excludeTripId == null || t.Id != excludeTripId.Value)))
        {
            slug = $"{baseSlug}-{counter++}";
        }

        return slug;
    }

    public static string Slugify(string text)
    {
        // Decompose unicode (e.g. é → e + combining accent) then drop non-ASCII
        var normalized = text.Normalize(NormalizationForm.FormKD);
        var ascii = Encoding.ASCII.GetString(Encoding.ASCII.GetBytes(normalized));

        // Lowercase, replace non-alphanumeric runs with a hyphen, trim leading/trailing hyphens
        var slug = Regex.Replace(ascii.ToLowerInvariant(), @"[^a-z0-9]+", "-").Trim('-');
        return string.IsNullOrEmpty(slug) ? "trip" : slug;
    }
}
