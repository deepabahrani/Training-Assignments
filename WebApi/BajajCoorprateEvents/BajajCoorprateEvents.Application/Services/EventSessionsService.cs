
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class EventSessionsService
{
    private readonly ICommonRepository<EventSession> _eventSessionRepository;

    public EventSessionsService(ICommonRepository<EventSession> eventSessionRepository)
    {
        _eventSessionRepository = eventSessionRepository;
    }

    public async Task<List<EventSession>> GetAllEventSessionsAsync()
    {
        return await _eventSessionRepository.GetAllAsync();
    }

    public async Task<EventSession> GetEventSessionDetails(int id)
    {
        return await _eventSessionRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertEventSession(EventSession eventSession)
    {
        return await _eventSessionRepository.AddAsync(eventSession);
    }

    public async Task<int> UpdateEventSession(EventSession eventSession)
    {
        return await _eventSessionRepository.UpdateAsync(eventSession);
    }

    public async Task<int> DeleteEventSession(int id)
    {
        return await _eventSessionRepository.DeleteAsync(id);
    }
}
