using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

public class StudentDB : IStudentDB
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;

    public StudentDB(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("MyDefaultConnection");
    }

    public List<Student> GetAll()
    {
        List<Student> list = new List<Student>();

        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            con.Open();

            string commandText = "SELECT * FROM Student";
            SqlCommand cmd = new SqlCommand(commandText, con);

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Student student = new Student();

                student.Id = Convert.ToInt32(reader["Id"]);
                student.StudentName = reader["StudentName"].ToString();
                student.Age = Convert.ToInt32(reader["Age"]);
                student.City = reader["City"].ToString();

                list.Add(student);
            }
        }

        return list;
    }

    public bool Create(Student student)
    {
        throw new NotImplementedException();
    }

    public bool Delete(int id)
    {
        throw new NotImplementedException();
    }

    public Student GetById(int id)
    {
        throw new NotImplementedException();
    }

    public bool Update(Student student)
    {
        throw new NotImplementedException();
    }
}