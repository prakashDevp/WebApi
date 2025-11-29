using Microsoft.AspNetCore.Mvc;
using SimpleWebApi.Models;
using SimpleWebApi.Services;

namespace SimpleWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]  // api/students
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAll());
        }

        // GET: api/students/1
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var student = _service.GetById(id);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = _service.Create(student);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/students/1
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, Student student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ok = _service.Update(id, student);
            if (!ok)
                return NotFound();

            return NoContent();
        }

        // PATCH: api/students/1
        [HttpPatch("{id:int}")]
        public IActionResult PartialUpdate(int id, [FromBody] dynamic patch)
        {
            string? name = patch?.name;
            int? age = patch?.age;

            var ok = _service.PartialUpdate(id, name, age);
            if (!ok)
                return NotFound();

            return NoContent();
        }

        // DELETE: api/students/1
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var ok = _service.Delete(id);
            if (!ok)
                return NotFound();

            return NoContent();
        }
    }
}
