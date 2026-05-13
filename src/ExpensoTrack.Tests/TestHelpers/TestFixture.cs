using Microsoft.EntityFrameworkCore;
using ExpensoTrack.Infrastructure.Data;

namespace ExpensoTrack.Tests.TestHelpers;

public static class TestFixture
{
    public static ApplicationDbContext CreateInMemoryContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }
}
