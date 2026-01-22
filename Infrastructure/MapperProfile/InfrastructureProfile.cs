using AutoMapper;

public class InfrastructureProfile : Profile
{
    public InfrastructureProfile()
    {
        CreateMap<Grade,GradeGetDto>();
        CreateMap<GradeInsertDto,Grade>();
        CreateMap<GradeUpdateDto,Grade>();
        CreateMap<Group,GroupGetDto>();
        CreateMap<GroupInsertDto,Group>();
        CreateMap<GroupUpdateDto,Group>();
        CreateMap<Student,StudentGetDto>();
        CreateMap<StudentInsertDto,Student>();
        CreateMap<StudentUpdateDto,Student>();
        CreateMap<Subject,SubjectGetDto>();
        CreateMap<SubjectInsertDto,Subject>();
        CreateMap<SubjectUpdateDto,Subject>();
        CreateMap<StudentSubject,StudentSubjectGetDto>();
        CreateMap<StudentSubjectInsertDto,StudentSubject>();
        CreateMap<StudentSubjectUpdateDto,StudentSubject>();
        CreateMap<Teacher,TeacherGetDto>();
        CreateMap<TeacherInsertDto,Teacher>();
        CreateMap<TeacherUpdateDto,Teacher>();
    }
}