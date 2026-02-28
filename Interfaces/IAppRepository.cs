using Repository.Models;

namespace Repository.Interfaces
{
    public interface IAppRepository
    {
        Task<List<App>> GetAllAsync();
        Task<App?> GetById(Guid id);
        Task<App?> GetbyName(string name);
        Task AddAsync(App app);
        Task<App?> Remove(Guid id);
        Task SaveAsync();
    }
}
