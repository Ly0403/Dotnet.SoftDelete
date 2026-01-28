using Dotnet.SoftDelete.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dotnet.SoftDelete.Infrastructure.Database;

public sealed class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=softdelete.db");

        // soft delete with interceptor
        optionsBuilder.AddInterceptors(new SoftDeleteInterceptor());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(builder =>
        {
            builder.ToTable("customers");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Email).IsRequired();
            builder.Property(x => x.Phone).IsRequired();
            builder.HasQueryFilter(x => !x.IsDeleted);
            builder.HasIndex(x => x.IsDeleted).HasFilter("isdeleted is 0");
        });
    }


}
