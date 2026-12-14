namespace ExaminationSystem.Application.Options
{
    /// <summary>
    /// Strongly typed view of the "JWT" configuration section.
    /// The signing key is never stored in the repository: it comes from configuration
    /// or, outside development, from the JWT__Key environment variable.
    /// </summary>
    public class JwtOptions
    {
        public const string SectionName = "JWT";

        public string Key { get; set; } = string.Empty;

        public string Issuer { get; set; } = "ExaminationSystem_Issuer";

        public string Audience { get; set; } = "Front_ExaminationSystem";

        public int DurationInMinutes { get; set; } = 60;
    }
}
