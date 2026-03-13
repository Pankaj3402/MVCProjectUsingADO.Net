public interface IStudentBL
{

    List<StudentModel> GetAll();

    StudentModel GetById(int id);

    bool Create(StudentModel student);

    bool Update(StudentModel student);

    bool Delete(int student);
}
