using Microsoft.AspNetCore.Mvc;
using UMS.BLL.Services;
namespace Library.WebApplicationMidterm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RegistrationsController : ControllerBase
    {
        private readonly IRegistrationService _registrationService;
        public RegistrationsController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }
        [HttpPost]
        public async Task<IActionResult> CreateRegistration([FromBody] Registration registration)
        {
            var createdRegistration = await _registrationService.CreateRegistrationAsync(registration);
            return CreatedAtAction(nameof(GetRegistrationById), new { id = createdRegistration.Id }, createdRegistration);
        }
        [HttpGet]
        public async Task<IActionResult> GetAllRegistrations()
        {
            var registrations = await _registrationService.GetAllRegistrationsAsync();
            return Ok(registrations);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRegistrationById(int id)
        {
            var registration = await _registrationService.GetRegistrationByIdAsync(id);
            if (registration == null)
            {
                return NotFound();
            }
            return Ok(registration);