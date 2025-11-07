using CRUD__Service.Models;
using CRUD__Service.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.CodeAnalysis;

namespace CRUD__Service.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : Controller
    {
        private readonly IStudentService _StudentService;

        public StudentController(IStudentService studentService)
        {
            _StudentService = studentService;
        }
        [HttpGet]

        public ActionResult<IEnumerable<Student>> GetAllStudents()
        {
            return Ok(_StudentService.GetAllStudents());
        }
        [HttpGet("{id}")]
        public ActionResult<Student> GetStudentById(int id)
        {
            var studentss = _StudentService.GetStudentById(id);
            if (studentss == null)
            {
                return NotFound();
            }
            return Ok(studentss);
        }
        [HttpPost]
        public ActionResult<Student> AddStudent(Student newStudent)
        {
            var studddent = _StudentService.AddStudent(newStudent);
            return Ok(studddent);
        }
        [HttpPut("{id}")]

        public ActionResult<Student> UpdateStudent(int id,Student UpdateStudent)
        {
            bool success = _StudentService.UpdateStudent(id, UpdateStudent);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
        [HttpDelete("{id}")]

        public ActionResult<Student> DeleteStudent(int id)
        {
            bool success = _StudentService.DeleteStudent(id);
            if (!success)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
