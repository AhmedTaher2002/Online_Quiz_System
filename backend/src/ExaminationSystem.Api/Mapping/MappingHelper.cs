using AutoMapper;
using ExaminationSystem.Application.Dtos.Auth;
using ExaminationSystem.Application.Dtos.Choice;
using ExaminationSystem.Application.Dtos.Course;
using ExaminationSystem.Application.Dtos.Exam;
using ExaminationSystem.Application.Dtos.Instructor;
using ExaminationSystem.Application.Dtos.Other;
using ExaminationSystem.Application.Dtos.Question;
using ExaminationSystem.Application.Dtos.Student;
using ExaminationSystem.Domain;
using ExaminationSystem.Api.ViewModels.Choice;
using ExaminationSystem.Api.ViewModels.Course;
using ExaminationSystem.Api.ViewModels.Exam;
using ExaminationSystem.Api.ViewModels.Instructor;
using ExaminationSystem.Api.ViewModels.Other;
using ExaminationSystem.Api.ViewModels.Question;
using ExaminationSystem.Api.ViewModels.Student;
using ExaminationSystem.Api.ViewModels.User;

namespace ExaminationSystem.Api.Mapping
{
    public class MappingHelper:Profile
    {
        public MappingHelper()
        {
            
            #region Auth Profile

            CreateMap<LoginViewModel, LoginDTO>().ReverseMap();
            CreateMap<Instructor, LoginDTO>()
                .ForMember(opt=>opt.EmailOrUsername,opt=>opt.MapFrom(opt=>opt.Email))
                .ForMember(opt => opt.EmailOrUsername, opt => opt.MapFrom(opt => opt.Username));
            CreateMap<Student, LoginDTO>()
                .ForMember(opt => opt.EmailOrUsername, opt => opt.MapFrom(opt => opt.Email))
                .ForMember(opt => opt.EmailOrUsername, opt => opt.MapFrom(opt => opt.Username));

            #endregion

            #region Choice Profile
            //Service
            CreateMap<Choice, GetAllChoicesDTO>().ReverseMap();
            CreateMap<Choice, GetChoiceByIdDTO>().ReverseMap();

            CreateMap<CreateChoiceDTO, Choice>().ReverseMap();
            CreateMap<UpdateChoiceDTO, Choice>().ReverseMap();

            //Controller
            CreateMap<GetAllChoicesDTO, GetAllChoicesViewModel>().ReverseMap();
            CreateMap<GetChoiceByIdDTO, GetChoiceByIdViewModel>().ReverseMap();

            CreateMap<CreateChoiceViewModel, CreateChoiceDTO>().ReverseMap();
            CreateMap<UpdateChoiceViewModel, UpdateChoiceDTO>().ReverseMap();

            #endregion

            #region Course Profile
            //service
            CreateMap<Course, GetAllCoursesDTO>()
                .ForMember(dest => dest.Instructor,
                    opt => opt.MapFrom(src => src.Instructor == null
                        ? null
                        : new GetInstructorInfoDTO
                        {
                            ID = src.Instructor.ID,
                            Name = src.Instructor.FullName
                        }));

            CreateMap<Course, GetByIdCourseDTO>()
                .ForMember(dest => dest.Instructor,
                    opt => opt.MapFrom(src => src.Instructor == null
                        ? null
                        : new GetInstructorInfoDTO
                        {
                            ID = src.Instructor.ID,
                            Name = src.Instructor.FullName
                        }));

            CreateMap<CreateCourseDTO, Course>();
            CreateMap<UpdateCourseDTO, Course>();

            // =========================
            // DTO -> ViewModel
            // =========================
            CreateMap<GetAllCoursesDTO, GetAllCoursesViewModel>();
            CreateMap<GetByIdCourseDTO, GetByIdCourseViewModel>();

            // 🔥 REQUIRED FIX
            CreateMap<GetInstructorInfoDTO, GetInstuctorInfoViewModel>();

            // =========================
            // ViewModel -> DTO
            // =========================
            CreateMap<CreateCourseViewModel, CreateCourseDTO>();
            CreateMap<UpdateCourseViewModel, UpdateCourseDTO>();
            #endregion

            #region Exam Profile

            //Service
            CreateMap<Exam, GetAllExamsDTO>();
            CreateMap<Exam, GetExamByIdDTO>();

            CreateMap<CreateExamDTO, Exam>();
            CreateMap<UpdateExamDTO, Exam>();

            //Controller
            CreateMap<GetAllExamsDTO, GetAllExamsViewModel>();
            CreateMap<GetExamByIdDTO, GetExamByIdViewModel>();

            CreateMap<CreateExamViewModel, CreateExamDTO>();
            CreateMap<UpdateExamViewModel, UpdateExamDTO>();

            #endregion

            #region Instructor Profile
            // Model -> DTO
            CreateMap<Instructor, GetAllInstructorsDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));
            CreateMap<Instructor, GetInstructorByIdDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));
            CreateMap<Instructor, GetInstructorInfoDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));

            // DTO -> Model
            CreateMap<CreateInstructorDTO, Instructor>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name));
            CreateMap<UpdateInstructorDTO, Instructor>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name));


            // DTO <-> ViewModel
            CreateMap<GetAllInstructorsDTO, GetAllInstructorsViewModel>();
            CreateMap<GetInstructorByIdDTO, GetInstructorByIdViewModel>();

            CreateMap<CreateInstructorViewModel, CreateInstructorDTO>();
            CreateMap<UpdateInstructorViewModel, UpdateInstructorDTO>();

            #endregion


            #region Question Profile

            //Service
            CreateMap<Question, GetAllQuestionsDTO>();
            CreateMap<Question, GetQuestionByIdDTO>();

            CreateMap<CreateQuestionDTO, Question>();
            CreateMap<UpdateQuestionDTO, Question>();

            //Controller
            CreateMap<GetAllQuestionsDTO, GetAllQuestionsViewModel>();
            CreateMap<GetQuestionByIdDTO, GetQuestionByIdViewModel>();

            CreateMap<CreateQuestionViewModel, CreateQuestionDTO>();
            CreateMap<UpdateQuestionViewModel, UpdateQuestionDTO>();

            #endregion

            #region Student Profile

            // Model -> DTO (read)
            CreateMap<Student, GetAllStudentsDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));
            CreateMap<Student, GetStudentByIdDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.FullName));

            // DTO -> Model (create / update)
            CreateMap<CreateStudentDTO, Student>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name));
            CreateMap<UpdateStudentDTO, Student>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.PasswordHash))
                // avoid overwriting navigation collections by default
                .ForMember(dest => dest.StudentCourses, opt => opt.Ignore())
                .ForMember(dest => dest.StudentExams, opt => opt.Ignore());

            // DTO <-> ViewModel (controller boundary)
            CreateMap<GetAllStudentsDTO, GetAllStudentsViewModel>();
            CreateMap<GetStudentByIdDTO, GetStudentByIdViewModel>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ID));

            CreateMap<CreateStudentViewModel, CreateStudentDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.PasswordHash));
            CreateMap<UpdateStudentViewModel, UpdateStudentDTO>()
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.PasswordHash));
            CreateMap<StudentCourseViewModel, StudentCourseDTO>();
            CreateMap<StudentCourseDTO, StudentCourse>();
            CreateMap<StudentCourse, StudentCourseDTO>();
            CreateMap<StudentCourseDTO, StudentCourseViewModel>();
            #endregion

            #region Other Profile

            // Request view models -> DTOs used by the services
            CreateMap<StudentExamViewModel, StudentExamDTO>().ReverseMap();
            CreateMap<StudentAnswerViewModel, StudentAnswerDTO>().ReverseMap();
            CreateMap<CourseExamViewModel, CourseExamDTO>().ReverseMap();
            CreateMap<ExamQuestionViewModel, ExamQuestionDTO>().ReverseMap();

            // DTOs -> entities
            CreateMap<StudentExamDTO, StudentExam>();
            CreateMap<StudentAnswerDTO, StudentAnswer>();
            CreateMap<ExamQuestionDTO, ExamQuestion>();

            // Projections used by the query services
            CreateMap<ExamQuestion, GetAllQuestionsDTO>()
                .ForMember(dest => dest.ID, opt => opt.MapFrom(src => src.QuestionId))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Question.Text))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Question.Level));

            CreateMap<StudentExam, GetExamsForStudentDTO>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Student.FullName))
                .ForMember(dest => dest.StudentId, opt => opt.MapFrom(src => src.StudentId.ToString()))
                .ForMember(dest => dest.getAllExamsDTO, opt => opt.MapFrom(src => new[] { src.Exam }));

            CreateMap<StudentAnswer, GetStudentAnswersDTO>()
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.Question.Text))
                .ForMember(dest => dest.Level, opt => opt.MapFrom(src => src.Question.Level))
                .ForMember(dest => dest.GetChoiceByIdDTO, opt => opt.MapFrom(src => src.Question.Choices));

            // DTOs -> view models returned by the controllers
            CreateMap<GetExamsForStudentDTO, GetExamsForStudentViewModel>()
                .ForMember(dest => dest.studentName, opt => opt.MapFrom(src => src.Name));
            CreateMap<GetStudentAnswersDTO, GetStudentAnswersViewModel>();

            #endregion

            

        }
    }
}
