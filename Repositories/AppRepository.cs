using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Repository.Interfaces;
using Repository.Models;
namespace Repository.Repositories
{
    public class AppRepository : IAppRepository
    {
        private readonly ApplicationDBContext _context;
        public AppRepository(ApplicationDBContext context)
        {
            _context = context;
        }
        public async Task<List<App>> GetAllAsync()
        {
            return await _context.Apps.ToListAsync();
        }
        public async Task<App?> GetById(Guid id)
        {
            return await _context.Apps.FirstOrDefaultAsync(a => a.Id == id);
        }
        public async Task<App?> GetbyName(string name)
        {
            return await _context.Apps.FirstOrDefaultAsync(x => EF.Functions.ILike(x.Name, name));
        }
        public async Task AddAsync(App app)
        {
            await _context.Apps.AddAsync(app);
        }
        public async Task<App?> Remove(Guid id)
        {
            var app = await _context.Apps.FirstOrDefaultAsync(x => x.Id == id);
            if (app == null)
            {
                return null;
            }
            else
            {
                _context.Apps.Remove(app);
                return app;
            }
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
