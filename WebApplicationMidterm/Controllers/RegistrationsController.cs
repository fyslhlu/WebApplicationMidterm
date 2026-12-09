using Microsoft.AspNetCore.Mvc;
using UMS.BLL.services.Interface;
using UMS.BLL.services;
using UMS.DAL.models;
using UMS.DAL.models;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IRegistrationService _service;

        public StudentsController(IRegistrationService service)
        {
            _service = service;
        }

        // GET api/students
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        // GET api/students/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        // POST api/students
        [HttpPost]
        public async Task<IActionResult> Add(Student student)
        {
            var ok = await _service.AddAsync(student);
            if (!ok) return BadRequest("First name is required and email must contain @");
            return Ok(student);
        }

        // PUT api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student student)
        {
            var ok = await _service.UpdateAsync(id, student);
            if (!ok) return NotFound();
            return NoContent();
        }

        // DELETE api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
    }
}