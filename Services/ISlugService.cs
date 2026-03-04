namespace TripMeUp.Services;

public interface ISlugService
{
    Task<string> GenerateAsync(string name, int? excludeTripId = null);
}
