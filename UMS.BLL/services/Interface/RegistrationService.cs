using UMS.DAL.models;
using UMS.DAL.repos;

namespace UMS.BLL.Services
{
    public class StudentService : IRegistrationService
    {
        private readonly IRegistrationService _repo;

        public StudentService(IRegistrationService repo)
        {
            _repo = repo;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<bool> AddAsync(Student student)
        {
            // Business rules
            if (string.IsNullOrWhiteSpace(student.FirstName)) return false;
            if (!student.Email.Contains("@")) return false;

            await _repo.AddAsync(Registration);
            return true;
        }

        public async Task<bool> UpdateAsync(int id, Student student)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            existing.FirstName = student.FirstName;
            existing.LastName = student.LastName;
            existing.Email = student.Email;
            existing.Phone = student.Phone;
            existing.DateOfBirth = student.DateOfBirth;

            await _repo.UpdateAsync(existing);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            await _repo.DeleteAsync(id);
            return true;
        }
    }
}