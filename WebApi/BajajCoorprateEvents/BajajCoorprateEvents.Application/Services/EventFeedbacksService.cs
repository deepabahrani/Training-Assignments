
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class EventFeedbacksService
{
    private readonly ICommonRepository<EventFeedback> _eventFeedbackRepository;

    public EventFeedbacksService(ICommonRepository<EventFeedback> eventFeedbackRepository)
    {
        _eventFeedbackRepository = eventFeedbackRepository;
    }

    public async Task<List<EventFeedback>> GetAllEventFeedbacksAsync()
    {
        return await _eventFeedbackRepository.GetAllAsync();
    }

    public async Task<EventFeedback> GetEventFeedbackDetails(int id)
    {
        return await _eventFeedbackRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertEventFeedback(EventFeedback eventFeedback)
    {
        return await _eventFeedbackRepository.AddAsync(eventFeedback);
    }

    public async Task<int> UpdateEventFeedback(EventFeedback eventFeedback)
    {
        return await _eventFeedbackRepository.UpdateAsync(eventFeedback);
    }

    public async Task<int> DeleteEventFeedback(int id)
    {
        return await _eventFeedbackRepository.DeleteAsync(id);
    }
}
