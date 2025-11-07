using CRUD__Service.Models;

namespace CRUD__Service.Services
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> Stud = new List<Student>()
        {
            new Student {Id=1,Name="Leo",Course="BCA"},
            new Student {Id=2,Name="Parthiban",Course="BBA"},
            new Student {Id=5,Name="Harold",Course="MBA"}
        };
        public IEnumerable<Student> GetAllStudents()
        {
            return Stud;
        }
        public Student GetStudentById(int id)
        {
            return Stud.FirstOrDefault(e => e.Id == id);

        }
        public Student AddStudent(Student updateStudent)
        {
            updateStudent.Id = Stud.Max(i => i.Id) + 1;
            Stud.Add(updateStudent);
            return updateStudent;
        }
        public bool UpdateStudent(int id,Student newStudent)
        {
            var updated = Stud.FirstOrDefault(i => i.Id == id);
            if (updated == null) return false;

            updated.Name = newStudent.Name;
            updated.Course = newStudent.Course;
            return true;

        }
        public bool DeleteStudent(int id)
        {
            var delete = Stud.FirstOrDefault(i => i.Id == id);
            if (Stud == null)
            
                return false;
            
            Stud.Remove(delete);
            return true;
          
        }
    }
}
