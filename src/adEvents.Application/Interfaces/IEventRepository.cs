using adEvents.Domain.Entities;

namespace adEvents.Application.Interfaces;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id);
    Task<List<Event>> ListAsync(bool publishedOnly);
    Task<List<Category>> ListCategoriesAsync();
    Task<bool> CategoryExistsAsync(int categoryId);
    void Add(Event ev);
}
