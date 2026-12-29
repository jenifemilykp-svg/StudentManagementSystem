
using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Data;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult GetAllStudent()
        {
            var students = _context.Students.ToList();
            return Ok(students);
        }

        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(student);


        }

        [HttpPost("bulk")]
        public IActionResult AddAllStudent(List<Student> students)
        {
            _context.Students.AddRange(students);
            _context.SaveChanges();
            return Ok(students);

        }

        [HttpPut("update/{id}")]

        public IActionResult UpdateStudent(int id,Student student)
        {
            var existingstudent = _context.Students.Find(id);
            if (existingstudent == null)
            {
                return NotFound("Student not found");

            }
            existingstudent.Name = student.Name;
            existingstudent.Department = student.Department;
            existingstudent.Age = student.Age;


            _context.SaveChanges();
            return Ok(existingstudent);

        }
        [HttpDelete("delete/{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var existing_id = _context.Students.Find(id);
            if (existing_id == null)
            {
                return NotFound( "Id not found");
            }
            _context.Students.Remove(existing_id);
            _context.SaveChanges();
            return Ok("deleted Successfully");
        }

    }
}
