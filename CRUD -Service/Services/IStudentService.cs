using CRUD__Service.Models;

namespace CRUD__Service.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAllStudents();
        Student GetStudentById(int id);

        Student AddStudent(Student newStudent);

        bool UpdateStudent(int id, Student updatedStudent);

        bool DeleteStudent(int id);
    }
}
