
using Bajaj.Events.Application.Contracts;
using Bajaj.Events.Domain;

namespace Bajaj.Events.Application.Services;

public class EventCategoriesService
{
    private readonly ICommonRepository<EventCategory> _eventCategoryRepository;

    public EventCategoriesService(ICommonRepository<EventCategory> eventCategoryRepository)
    {
        _eventCategoryRepository = eventCategoryRepository;
    }

    public async Task<List<EventCategory>> GetAllEventCategoriesAsync()
    {
        return await _eventCategoryRepository.GetAllAsync();
    }

    public async Task<EventCategory> GetEventCategoryDetails(int id)
    {
        return await _eventCategoryRepository.GetByIdAsync(id);
    }

    public async Task<int> InsertEventCategory(EventCategory eventCategory)
    {
        return await _eventCategoryRepository.AddAsync(eventCategory);
    }

    public async Task<int> UpdateEventCategory(EventCategory eventCategory)
    {
        return await _eventCategoryRepository.UpdateAsync(eventCategory);
    }

    public async Task<int> DeleteEventCategory(int id)
    {
        return await _eventCategoryRepository.DeleteAsync(id);
    }
}
