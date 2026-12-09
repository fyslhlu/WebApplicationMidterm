namespace UMS.DAL.repos.Interfaces
{
    public interface IRegistrationRepository
    {
        Task<RegistrationRepository?> GetRegistrationByIdAsync(int id);
        Task<bool> StudentExistsAsync(int studentId);
        Task<int> CreateRegistrationAsync(RegistrationRepository);
        Task AddAsync(RegistrationRepository registration);
        Task<IEnumerable<RegistrationRepository>> GetAllRegistrationsAsync();
        Task SaveChanges();



    }
}
