using Microsoft.EntityFrameworkCore;
using RestauranteNFcode.Data;

namespace RestauranteNFcode.Tests.Helpers;

internal static class TestDbContextFactory
{
    public static RestauranteDbContext Create()
    {
        var options = new DbContextOptionsBuilder<RestauranteDbContext>()
            .UseInMemoryDatabase($"restaurante-tests-{Guid.NewGuid()}")
            .Options;

        var context = new RestauranteDbContext(options);
        context.Database.EnsureCreated();
        return context;
    }
}
