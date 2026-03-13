
using AutoMapper;

public class StudentBL : IStudentBL
{

    IStudentDB _db;

    IMapper _mapper;

    public StudentBL(IStudentDB db,IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

  
    public bool Create(StudentModel student)
    {

        Student student1 = _mapper.Map<Student>(student);
        throw new NotImplementedException();
    }

    public bool Delete(int student)
    {
        throw new NotImplementedException();
    }

    public List<StudentModel> GetAll()
    {
        var students = _db.GetAll();

        //List<StudentModel> uiStudents = students.Select(c => new StudentModel()
        //{ Id = c.Id, StudentName = c.StudentName, Age = c.Age, City = c.City}).ToList();

        List<StudentModel> uiStudents = _mapper.Map<List<StudentModel>>(students);

        uiStudents.Sort((x, y) => x.StudentName.CompareTo(y.StudentName));

        return uiStudents;
    }

    public StudentModel GetById(int id)
    {
        Student student = _db.GetById(id);  

        StudentModel model = _mapper.Map<StudentModel>(student);

        throw new NotImplementedException();
    }

    public bool Update(StudentModel student)
    {
        throw new NotImplementedException();
    }
}