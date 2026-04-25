using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Interfaces.Common;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Linq.Expressions;
using System.Reflection.Emit;

namespace GearTrack.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<User>, IAppDbContext
    {
        private readonly ITenantProvider _tenantProvider;

        public AppDbContext(DbContextOptions<AppDbContext> options, ITenantProvider tenantProvider)
         : base(options)
        {
            _tenantProvider = tenantProvider;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Automatyczny filtr dla wszystkich encji implementujących ITenantEntity
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(CreateFilterExpression(entityType.ClrType));
                }
            }
        }

        // Dynamiczne tworzenie wyrażenia: e => e.TenantId == _tenantProvider.GetTenantId()
        private LambdaExpression CreateFilterExpression(Type entityType)
        {
            var parameter = Expression.Parameter(entityType, "e");
            var property = Expression.Property(parameter, nameof(ITenantEntity.TenantId));
            var tenantId = Expression.Constant(_tenantProvider.GetTenantId());
            var body = Expression.Equal(property, tenantId);
            return Expression.Lambda(body, parameter);
        }
    }
}