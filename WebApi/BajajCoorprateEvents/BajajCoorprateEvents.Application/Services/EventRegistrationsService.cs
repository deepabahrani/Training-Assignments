
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class EventRegistrationsService
{
    private readonly ICommonRepository<EventRegistration> _eventRegistrationRepository;

    public EventRegistrationsService(ICommonRepository<EventRegistration> eventRegistrationRepository)
    {
        _eventRegistrationRepository = eventRegistrationRepository;
    }

    public async Task<List<EventRegistration>> GetAllEventRegistrationsAsync()
    {
        return await _eventRegistrationRepository.GetAllAsync();
    }

    public async Task<EventRegistration> GetEventRegistrationDetails(int id)
    {
        return await _eventRegistrationRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertEventRegistration(EventRegistration eventRegistration)
    {
        return await _eventRegistrationRepository.AddAsync(eventRegistration);
    }

    public async Task<int> UpdateEventRegistration(EventRegistration eventRegistration)
    {
        return await _eventRegistrationRepository.UpdateAsync(eventRegistration);
    }

    public async Task<int> DeleteEventRegistration(int id)
    {
        return await _eventRegistrationRepository.DeleteAsync(id);
    }
}
