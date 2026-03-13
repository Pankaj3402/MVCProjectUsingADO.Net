using AutoMapper;

public class MyAppMapping : Profile
{
    public MyAppMapping()
    {
        CreateMap<Student , StudentModel>().ReverseMap();   
    }
}