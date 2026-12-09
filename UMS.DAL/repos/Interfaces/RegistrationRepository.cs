using Microsoft.EntityFrameworkCore;
namespace UMS.DAL.repos.Interfaces

{
    public class RegistrationRepository
    {
        private readonly DbContext _context;
        public RegistrationRepository(DbContext context)
        {
            _context = context;
        }
        public async Task<RegistrationRepository?> GetRegistrationByIdAsync(int id)
        {
            return await _context.Set<RegistrationRepository>().FindAsync(id);
        }
        public async Task<bool> StudentExistsAsync(int studentId)
        {
            return await _context.Set<RegistrationRepository>().AnyAsync(r => r.Id == studentId);
        }
        public async Task<int> CreateRegistrationAsync(RegistrationRepository registration)
        {
            _context.Set<RegistrationRepository>().Add(registration);
            await _context.SaveChangesAsync();
            return registration.Id;
        }
        public async Task AddAsync(RegistrationRepository registration)
        {
            await _context.Set<RegistrationRepository>().AddAsync(registration);
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<RegistrationRepository>> GetAllRegistrationsAsync()
        {
            return await _context.Set<RegistrationRepository>().ToListAsync();
        }
        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }

    }
}
