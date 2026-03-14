using AutoMapper;

public class StudentBL : IStudentBL
{
    private readonly IStudentDB _db;
    private readonly IMapper _mapper;

    public StudentBL(IStudentDB db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public List<StudentModel> GetAll()
    {
        var students = _db.GetAll();
        return _mapper.Map<List<StudentModel>>(students);
    }

    public StudentModel GetById(int id)
    {
        var student = _db.GetById(id);
        return _mapper.Map<StudentModel>(student);
    }

    public bool Create(StudentModel student)
    {
        var entity = _mapper.Map<Student>(student);
        return _db.Create(entity);
    }

    public bool Update(StudentModel student)
    {
        var entity = _mapper.Map<Student>(student);
        return _db.Update(entity);
    }

    public bool Delete(int id)
    {
        return _db.Delete(id);
    }
}