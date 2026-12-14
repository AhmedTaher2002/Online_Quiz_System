using ExaminationSystem.Application.Abstractions;
using ExaminationSystem.Application.Options;
using ExaminationSystem.Api.Mapping;
using ExaminationSystem.Infrastructure.Security;
using ExaminationSystem.Infrastructure.Persistence;
using System.IdentityModel.Tokens.Jwt;
using Xunit;

namespace ExaminationSystem.Tests.Helper
{
    public class JwtTokenGeneratorTests
    {
        [Fact]
        public void CreateToken_carries_the_user_id_name_and_role()
        {
            var options = new JwtOptions { Key = new string('k', 64), DurationInMinutes = 30 };
            var generator = new JwtTokenGenerator(options);

            var token = generator.CreateToken(7, "Mona Adel", "Instructor");

            var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
            Assert.Equal("7", parsed.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.NameId).Value);
            Assert.Equal("Mona Adel", parsed.Claims.Single(claim => claim.Type == JwtRegisteredClaimNames.UniqueName).Value);
            Assert.Equal("Instructor", parsed.Claims.Single(claim => claim.Type == "role").Value);
            Assert.Equal(options.Issuer, parsed.Issuer);
            Assert.Contains(options.Audience, parsed.Audiences);
        }

        [Fact]
        public void CreateToken_uses_the_configured_lifetime()
        {
            var options = new JwtOptions { Key = new string('k', 64), DurationInMinutes = 45 };
            var generator = new JwtTokenGenerator(options);

            var token = generator.CreateToken(1, "Yara Hassan", "Student");

            var parsed = new JwtSecurityTokenHandler().ReadJwtToken(token);
            var lifetime = parsed.ValidTo - parsed.ValidFrom;
            Assert.Equal(45, Math.Round(lifetime.TotalMinutes));
        }

        [Fact]
        public void CreateToken_requires_options()
        {
            Assert.Throws<ArgumentNullException>(() => new JwtTokenGenerator(null!));
        }
    }
}
