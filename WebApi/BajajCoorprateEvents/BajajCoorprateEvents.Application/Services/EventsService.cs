
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class EventsService
{
    private readonly ICommonRepository<Event> _eventRepository;

    public EventsService(ICommonRepository<Event> eventRepository)
    {
        _eventRepository = eventRepository;
    }

    public async Task<List<Event>> GetAllEventsAsync()
    {
        return await _eventRepository.GetAllAsync();
    }

    public async Task<Event> GetEventDetails(int id)
    {
        return await _eventRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertEvent(Event eventDetails)
    {
        return await _eventRepository.AddAsync(eventDetails);
    }

    public async Task<int> UpdateEvent(Event eventDetails)
    {
        return await _eventRepository.UpdateAsync(eventDetails);
    }

    public async Task<int> DeleteEvent(int id)
    {
        return await _eventRepository.DeleteAsync(id);
    }
}
