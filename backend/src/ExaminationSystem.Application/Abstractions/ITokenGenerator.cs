namespace ExaminationSystem.Application.Abstractions
{
    public interface ITokenGenerator
    {
        string CreateToken(int userId, string name, string role);
    }
}
