using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentApiController : ControllerBase
    {
        private readonly MyDbContext _context;

        // Constructor
        public StudentApiController(MyDbContext context)
        {
            _context = context; // _context ko assign karein
        } 

        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            // _context use karein na ke DbContext class ka naam
            var data = await _context.Students.ToListAsync();
            return Ok(data);
        }


        [HttpGet("{id}")]
        
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var Student =await _context.Students.FindAsync(id);
            if (Student == null)
            {
                return NotFound();
            }
            return Student;

    }
    [HttpPost]
    public async Task<ActionResult<Student>> CreateStudent([FromForm] Student std)

        {
            await _context.Students.AddAsync(std);
            await _context.SaveChangesAsync();
            return Ok(std); 
            }

    [HttpPut("{id}")]
    public async Task<ActionResult<Student>> UpdateStudent(int id, [FromBody] Student std)
        {
            if (id != std.Id)
            {
                return BadRequest("ID mismatch");
            }

            var existing = await _context.Students.FindAsync(id);
            if (existing == null)
            {
                return NotFound();
            }

            existing.StudentName = std.StudentName;
            existing.Age = std.Age;
            existing.RollNumber = std.RollNumber;

            await _context.SaveChangesAsync();
            return Ok(existing);
        }

    [HttpDelete("{id}")]
    public async Task<ActionResult<Student>> DeleteStudent(int id)
        {
            var Student = await _context.Students.FindAsync(id);
            if (Student == null)
            {
                return NotFound();
            }
            _context.Students.Remove(Student);
            await _context.SaveChangesAsync();
            return Ok(Student);
        }

}
}