using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using AIOService.Configuration;
using AIOService.Web;

namespace AIOService.EntityFrameworkCore
{
    /* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
    public class AIOServiceDbContextFactory : IDesignTimeDbContextFactory<AIOServiceDbContext>
    {
        public AIOServiceDbContext CreateDbContext(string[] args)
        {
            var builder = new DbContextOptionsBuilder<AIOServiceDbContext>();
            var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());
            AIOServiceConsts.ConnectionString = configuration.GetConnectionString(AIOServiceConsts.ConnectionStringName);
            //保存的集合中
            AIOServiceConsts.CacheConnString(AIOServiceConsts.ConnectionStringName, AIOServiceConsts.ConnectionString);
            AIOServiceDbContextConfigurer.Configure(builder, AIOServiceConsts.ConnectionString);
            return new AIOServiceDbContext(builder.Options);
        }
    }
}
