namespace Library.BLL.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;
    public RegistrationService(IRegistrationRepository registrationRepository)
    {
        _registrationRepository = registrationRepository;
    }
    public async Task<Registration> CreateRegistrationAsync(Registration registration)
    {
        return await _registrationRepository.CreateRegistrationAsync(registration);
    }
    public async Task<IEnumerable<Registration>> GetAllRegistrationsAsync()
    {
        return await _registrationRepository.GetAllRegistrationsAsync();
    }
    public async Task<Registration> GetRegistrationByIdAsync(int id)
    {
        return await _registrationRepository.GetRegistrationByIdAsync(id);
    }
    public async Task<Registration> UpdateRegistrationAsync(Registration registration)
    {
        return await _registrationRepository.UpdateRegistrationAsync(registration);
    }
    public async Task<bool> DeleteRegistrationAsync(int id)
    {
        return await _registrationRepository.DeleteRegistrationAsync(id);