using ado_pract.Data;
using ado_pract.Model;
using Microsoft.Data.SqlClient;
using System.Data;


namespace ado_pract.Service
{
    public class StudentService:IService
    {
        private readonly DbConnection _connection;
        public StudentService(DbConnection connection)
        {
            _connection = connection;
        }
        public Student AddStudent(Student student)
        {
            using(SqlConnection con=_connection.GetConnection())
            {
                con.Open();
                string query = @"INSERT INTO Student(Name,Age,Salary)
                               VALUES(@Name,@Age,@Salary);
                               SELECT SCOPE_IDENTITY();";
                using(SqlCommand cmd=new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Name", student.Name);
                    cmd.Parameters.AddWithValue("@Age", student.Age);
                    cmd.Parameters.AddWithValue("@Salary", student.Salary);
                    int Id=Convert.ToInt32(cmd.ExecuteScalar());
                    student.Id = Id;
                    return student;
                }

            }
        }
       public List<Student> GetStudent()
        {
            List<Student> students = new List<Student>();
            using (SqlConnection con = _connection.GetConnection())
            {
                con.Open();
                //string query = "SELECT * FROM Student";
                //using(SqlCommand cmd=new SqlCommand(query, con))
                using(SqlCommand cmd=new SqlCommand("GetStudent",con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    using(SqlDataReader reader=cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student();
                            student.Id = Convert.ToInt32(reader["Id"]);
                            student.Name = reader["name"].ToString();
                            student.Age = Convert.ToInt32(reader["Age"]);
                            student.Salary = Convert.ToInt32(reader["salary"]);
                            students.Add(student);
                        }
                    }
                }
            }
            return students;
        }
        public Student UpdateStudent(int Id, Student student)
        {
            using(SqlConnection con = _connection.GetConnection())
            {
                con.Open();
                string query = @"UPDATE Student SET
                               Name=@Name,
                               Age=@Age,
                               Salary=@Salary
                               WHERE Id=@Id";
                using(SqlCommand cmd=new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Id", Id);
                    cmd.Parameters.AddWithValue("@Name", student.Name);
                    cmd.Parameters.AddWithValue("@Age", student.Age);
                    cmd.Parameters.AddWithValue("@Salary", student.Salary);
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        return null;
                    }
                    return student;
                }
            }
        }
        public bool DeleteStudent(int id)
        {
            using (SqlConnection connection = _connection.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Student WHERE Id=@Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int rows = command.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }


    }  
}
