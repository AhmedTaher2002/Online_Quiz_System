using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Infrastructure.Persistence;
using ExaminationSystem.Domain;
using Microsoft.EntityFrameworkCore;

namespace ExaminationSystem.Infrastructure.Repositories
{
    public class ExamQuestionRepository : IExamQuestionRepository
    {

        private readonly Context _context;

        public ExamQuestionRepository(Context context)
        {
            _context = context;
        }

        public async Task<ExamQuestion?> Get(int examId, int quetionId)
        {
            var res = await _context.ExamQuestions.AsNoTracking().FirstOrDefaultAsync(eq => eq.ExamId == examId && eq.QuestionId == quetionId && !eq.IsDeleted);
            return res;
        }

        public IQueryable<ExamQuestion> GetWithTracking() { 
            return _context.ExamQuestions.AsTracking().AsQueryable();
        }

        public async Task<bool> Add(ExamQuestion examQuestion)
        {
            _context.ExamQuestions.Add(examQuestion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Update(ExamQuestion examQuestion)
        {
            _context.ExamQuestions.Update(examQuestion);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task SoftDelete(int examId, int questionId)
        {
            var res = GetWithTracking().FirstOrDefault(a=>a.ExamId== examId&& a.QuestionId== questionId&& !a.IsDeleted) ??throw new Exception("exam Question Not Found"); 
            res.IsDeleted = true;
            _context.ExamQuestions.Update(res);
            await _context.SaveChangesAsync();
        }

        public async Task HardDelete(int examId, int questionId)
        {
            var res = GetWithTracking().FirstOrDefault(a => a.ExamId == examId && a.QuestionId == questionId && !a.IsDeleted);
            if (res == null)
                if (res == null)
                throw new Exception("ExamQuestion Not Found");
             _context.ExamQuestions.Remove(res);
             await _context.SaveChangesAsync();
        }

        public IEnumerable<ExamQuestion> GetQuestionsByExam(int examId)
        {
            var Questions = _context.ExamQuestions
                .AsTracking()
                .Include(eq => eq.Question)
                .Where(eq => eq.ExamId == examId && !eq.IsDeleted)
                .ToList();
            return Questions;
        }

        public bool IsAssigned(int examId,int questionId)
        {
            return _context.ExamQuestions.Any(eq => eq.ExamId == examId && eq.QuestionId == questionId && !eq.IsDeleted);
        }

        public bool RemoveQuestion(int examId, int questionId)
        {
            var eq = _context.ExamQuestions.FirstOrDefault(x => x.ExamId == examId && x.QuestionId == questionId);

            if (eq == null)
                return false;

            _context.ExamQuestions.Remove(eq);
            _context.SaveChanges();
            return true;
        }

        public async Task RemoveAllQuestionsFromExam(int examId)
        {
            var questions = _context.ExamQuestions.Where(eq => eq.ExamId == examId);

            _context.ExamQuestions.RemoveRange(questions);
            await _context.SaveChangesAsync();
        }
    }
}
