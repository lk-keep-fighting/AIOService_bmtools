using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace AIOService.EntityFrameworkCore
{
    public static class AIOServiceDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<AIOServiceDbContext> builder, string connectionString)
        {
            //builder.UseSqlServer(connectionString,b=>b.UseRowNumberForPaging());
            builder.UseMySql(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<AIOServiceDbContext> builder, DbConnection connection)
        {
            //builder.UseSqlServer(connection,b=>b.UseRowNumberForPaging());
            builder.UseMySql(connection);
        }
    }
}
