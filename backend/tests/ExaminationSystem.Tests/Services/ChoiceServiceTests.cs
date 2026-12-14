using ExaminationSystem.Application.Dtos.Choice;
using ExaminationSystem.Domain.Enums;
using ExaminationSystem.Infrastructure.Repositories;
using ExaminationSystem.Application.Services;
using ExaminationSystem.Tests.Support;
using Xunit;

namespace ExaminationSystem.Tests.Services
{
    public class ChoiceServiceTests
    {
        private static ChoiceService CreateService(TestDatabase database)
        {
            return new ChoiceService(
                database.Mapper,
                new ChoiceRepository(database.Context),
                new QuestionRepository(database.Context));
        }

        [Fact]
        public async Task Create_refuses_the_same_text_on_the_same_question()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var question = database.AddQuestion(instructor.ID);
            database.AddChoice(question.ID, false, "42");
            var service = CreateService(database);

            var result = await service.Create(new CreateChoiceDTO { Text = "42", IsCorrect = true, QuestionId = question.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.ChoiceNotCreated, result.IsError);
        }

        [Fact]
        public async Task Create_refuses_an_unknown_question()
        {
            using var database = new TestDatabase();
            var service = CreateService(database);

            var result = await service.Create(new CreateChoiceDTO { Text = "Answer", IsCorrect = true, QuestionId = 404 });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.ChoiceNotCreated, result.IsError);
        }

        [Fact]
        public async Task Create_stores_the_choice()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var question = database.AddQuestion(instructor.ID);
            var service = CreateService(database);

            var result = await service.Create(new CreateChoiceDTO { Text = "Answer", IsCorrect = true, QuestionId = question.ID });

            Assert.True(result.IsSuccess);
            Assert.Single(database.Context.Choices.Where(choice => choice.QuestionId == question.ID));
        }

        [Fact]
        public async Task Update_accepts_a_choice_whose_text_did_not_change()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var question = database.AddQuestion(instructor.ID);
            var choice = database.AddChoice(question.ID, false, "42");
            var service = CreateService(database);

            var result = await service.Update(choice.ID, new UpdateChoiceDTO
            {
                Text = "42",
                IsCorrect = true,
                QuestionId = question.ID
            });

            Assert.True(result.IsSuccess);
            var stored = database.Context.Choices.Single(c => c.ID == choice.ID);
            Assert.True(stored.IsCorrect);
        }

        [Fact]
        public async Task Update_refuses_a_text_that_another_choice_already_uses()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var question = database.AddQuestion(instructor.ID);
            database.AddChoice(question.ID, false, "42");
            var second = database.AddChoice(question.ID, false, "43");
            var service = CreateService(database);

            var result = await service.Update(second.ID, new UpdateChoiceDTO
            {
                Text = "42",
                IsCorrect = false,
                QuestionId = question.ID
            });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.ChoiceNotUpdated, result.IsError);
        }

        [Fact]
        public async Task Update_reports_a_missing_choice()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var question = database.AddQuestion(instructor.ID);
            var service = CreateService(database);

            var result = await service.Update(404, new UpdateChoiceDTO { Text = "x", QuestionId = question.ID });

            Assert.False(result.IsSuccess);
            Assert.Equal(ErrorCode.ChoiceNotFound, result.IsError);
        }

        [Fact]
        public async Task GetChoiceForQuestionID_returns_only_that_questions_choices()
        {
            using var database = new TestDatabase();
            var instructor = database.AddInstructor();
            var first = database.AddQuestion(instructor.ID, "First");
            var second = database.AddQuestion(instructor.ID, "Second");
            database.AddChoice(first.ID, true, "A");
            database.AddChoice(second.ID, true, "B");
            var service = CreateService(database);

            var result = await service.GetChoiceForQuestionID(first.ID);

            Assert.True(result.IsSuccess);
            Assert.Single(result.Data!);
        }
    }
}
