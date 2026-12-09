using UMS.DAL.models;
namespace UMS.BLL.Services
{
    public interface IRegistrationService
    {
        Task<List<Registration>> GetAllAsync();
        Task<Registration?> GetByIdAsync(int id);
        Task<bool> AddAsync(Registration registration);
        Task<bool> UpdateAsync(int id, Registration registration);
        Task<bool> DeleteAsync(int id);
    }
}