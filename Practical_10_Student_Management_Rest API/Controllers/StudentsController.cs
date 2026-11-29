
using Microsoft.AspNetCore.Mvc;
using Practical_10.Models;

namespace Practical_10.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // In-memory list to store student records
        private static readonly List<Student> _students = new()
        {
            new Student
            {
                StudentId = 1,
                Name = "Krish Kothari",
                Age = 20,
                Email = "krish.kothari@gmail.com",
                Course = "Computer Engineering"
            },
            new Student
            {
                StudentId = 2,
                Name = "Manan Dave",
                Age = 21,
                Email = "manan.dave@gmail.com",
                Course = "MCA"
            }
        };

        // GET: api/students
        // Get all students
        [HttpGet]
        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(_students);
        }

        // GET: api/students/{id}
        // Get student by ID
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var student = _students.FirstOrDefault(
                s => s.StudentId == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = $"Student with ID {id} not found."
                });
            }

            return Ok(student);
        }

        // POST: api/students
        // Add a new student
        [HttpPost]
        public ActionResult<Student> AddStudent(
            [FromBody] Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Auto-increment ID
            int newId = _students.Any()
                ? _students.Max(s => s.StudentId) + 1
                : 1;

            student.StudentId = newId;

            _students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.StudentId },
                student);
        }

        // PUT: api/students/{id}
        // Update student details
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(
            int id, [FromBody] Student updatedStudent)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var student = _students.FirstOrDefault(
                s => s.StudentId == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = $"Student with ID {id} not found."
                });
            }

            student.Name = updatedStudent.Name;
            student.Age = updatedStudent.Age;
            student.Email = updatedStudent.Email;
            student.Course = updatedStudent.Course;

            return Ok(new
            {
                message = "Student updated successfully.",
                student
            });
        }

        // DELETE: api/students/{id}
        // Delete a student
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _students.FirstOrDefault(
                s => s.StudentId == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = $"Student with ID {id} not found."
                });
            }

            _students.Remove(student);

            return Ok(new
            {
                message = $"Student with ID {id} deleted successfully."
            });
        }
    }
}
