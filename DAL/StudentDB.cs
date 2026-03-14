using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

public class StudentDB : IStudentDB
{
    private readonly string _connectionString;

    public StudentDB(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MyDefaultConnection");
    }

    public List<Student> GetAll()
    {
        List<Student> students = new List<Student>();

        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            string query = "SELECT Id, StudentName, Age, City FROM Student ORDER BY StudentName";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Student student = new Student
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    StudentName = reader["StudentName"].ToString(),
                    Age = Convert.ToInt32(reader["Age"]),
                    City = reader["City"].ToString()
                };

                students.Add(student);
            }
        }

        return students;
    }

    public Student GetById(int id)
    {
        Student student = null;

        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            string query = "SELECT Id, StudentName, Age, City FROM Student WHERE Id=@Id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            con.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                student = new Student
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    StudentName = reader["StudentName"].ToString(),
                    Age = Convert.ToInt32(reader["Age"]),
                    City = reader["City"].ToString()
                };
            }
        }

        return student;
    }

    public bool Create(Student student)
    {
        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            string query = "INSERT INTO Student (StudentName, Age, City) VALUES (@StudentName, @Age, @City)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@StudentName", SqlDbType.VarChar).Value = student.StudentName;
            cmd.Parameters.Add("@Age", SqlDbType.Int).Value = student.Age;
            cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = student.City;

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            return rowsAffected > 0;
        }
    }

    public bool Update(Student student)
    {
        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            string query = @"UPDATE Student 
                             SET StudentName=@StudentName,
                                 Age=@Age,
                                 City=@City
                             WHERE Id=@Id";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = student.Id;
            cmd.Parameters.Add("@StudentName", SqlDbType.VarChar).Value = student.StudentName;
            cmd.Parameters.Add("@Age", SqlDbType.Int).Value = student.Age;
            cmd.Parameters.Add("@City", SqlDbType.VarChar).Value = student.City;

            con.Open();

            int rowsAffected = cmd.ExecuteNonQuery();

            return rowsAffected > 0;
        }
    }

    public bool Delete(int id)
    {
        using (SqlConnection con = new SqlConnection(_connectionString))
        {
            string query = "DELETE FROM Student WHERE Id=@Id";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();

            int rows = cmd.ExecuteNonQuery();

            return rows > 0;
        }
    }
}