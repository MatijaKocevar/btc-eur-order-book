using Microsoft.EntityFrameworkCore;

namespace BsgOrderBook.Web.Data;

public static class PersistenceSetup
{
    public static IServiceCollection AddAuditPersistence(
        this IServiceCollection services,
        IConfiguration configuration) =>
        services
            .AddDbContextFactory<AuditDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("Audit")))
            .AddSingleton<ISnapshotAuditStore, SnapshotAuditStore>();
}
