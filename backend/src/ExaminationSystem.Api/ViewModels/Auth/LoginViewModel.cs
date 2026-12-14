namespace ExaminationSystem.Api.ViewModels.User
{
    public class LoginViewModel
    {
        public string EmailOrUsername { get; set; }= null!;
        public string Password { get; set; } = null!;
    }
}
