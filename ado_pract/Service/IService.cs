using ado_pract.Model;

namespace ado_pract.Service
{
    public interface IService
    {
        Student AddStudent(Student student);
        List<Student> GetStudent();

        Student UpdateStudent(int Id, Student student);
        bool DeleteStudent(int id);

    }
}
