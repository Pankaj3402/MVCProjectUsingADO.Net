public interface IStudentDB
{ 
    List<Student> GetAll();

    Student GetById(int id);

    bool Create (Student student);

    bool Update (Student student);

    bool Delete (int student);


 


}