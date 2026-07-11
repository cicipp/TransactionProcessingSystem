using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TPS.Domain.Entities;
using TPS.Infrastructure.Persistence;
using Xunit;

namespace TPS.Tests.IntegrationTests
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task AddUser_Should_PersistInDatabase()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "Test_User_Db")
                .Options;

            using (var context = new AppDbContext(options))
            {
                var repo = new Repository<User>(context);
                var user = new User { Id = "123", Username = "abc", Email = "abc@gmail.com" };

                // Act
                await repo.AddAsync(user);
                await repo.SaveChangesAsync();
            }

            // Assert
            using (var contextAssert = new AppDbContext(options))
            {
                var entity = await contextAssert.Users.FindAsync("123");
                Assert.NotNull(entity);
                Assert.Equal("abc", entity.Username);
            }
        }
    }
}