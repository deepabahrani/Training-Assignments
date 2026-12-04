
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class VenuesService
{
    private readonly ICommonRepository<Venue> _venueRepository;

    public VenuesService(ICommonRepository<Venue> venueRepository)
    {
        _venueRepository = venueRepository;
    }

    public async Task<List<Venue>> GetAllVenuesAsync()
    {
        return await _venueRepository.GetAllAsync();
    }

    public async Task<Venue> GetVenueDetails(int id)
    {
        return await _venueRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertVenue(Venue venue)
    {
        return await _venueRepository.AddAsync(venue);
    }

    public async Task<int> UpdateVenue(Venue venue)
    {
        return await _venueRepository.UpdateAsync(venue);
    }

    public async Task<int> DeleteVenue(int id)
    {
        return await _venueRepository.DeleteAsync(id);
    }
}
