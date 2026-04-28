using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Interfaces.Common;
using GearTrack.Domain.Common.Entities;
using GearTrack.Domain.Common.Interfaces;
using GearTrack.Domain.Inventory.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Options;
using System.Linq.Expressions;

namespace GearTrack.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<User,IdentityRole<Guid>,Guid>, IAppDbContext
    {
        public DbSet<Equipment> Equipment { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options)
         : base(options)
        {
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            // Automatyczny filtr dla wszystkich encji implementujących ITenantEntity
            //foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            //{
            //    if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            //    {
            //        modelBuilder.Entity(entityType.ClrType).HasQueryFilter(CreateFilterExpression(entityType.ClrType));
            //    }
            //}
        }

        // Dynamiczne tworzenie wyrażenia: e => e.TenantId == _tenantProvider.GetTenantId()
        //private LambdaExpression CreateFilterExpression(Type entityType)
        //{
        //    var parameter = Expression.Parameter(entityType, "e");
        //    var property = Expression.Property(parameter, nameof(ITenantEntity.TenantId));
        //    var tenantId = Expression.Constant(_tenantProvider.GetTenantId());
        //    var body = Expression.Equal(property, tenantId);
        //    return Expression.Lambda(body, parameter);
        //}

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.ReplaceService<IMigrationsSqlGenerator, TenantSqlGenerator>();
        }
    }
}