using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Day3Api.Data;

public class DesignTimeFactory : IDesignTimeDbContextFactory<ShopDbContext>
{
    public ShopDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json").AddUserSecrets<DesignTimeFactory>(optional: true)
            .AddEnvironmentVariables().Build();
        var connection = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Configure DefaultConnection.");
        return new ShopDbContext(new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlServer(connection).Options);
    }
}
