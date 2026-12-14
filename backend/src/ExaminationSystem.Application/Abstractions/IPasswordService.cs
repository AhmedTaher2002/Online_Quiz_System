namespace ExaminationSystem.Application.Abstractions
{
    public interface IPasswordService

    {
        string Hash(string password);

        bool Verify(string storedHash, string password);
    }
}
