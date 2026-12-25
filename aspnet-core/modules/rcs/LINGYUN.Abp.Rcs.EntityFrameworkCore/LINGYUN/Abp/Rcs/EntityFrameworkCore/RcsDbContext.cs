using LINGYUN.Abp.DataProtection.EntityFrameworkCore;
using LINGYUN.Abp.Rcs.Authors;
using LINGYUN.Abp.Rcs.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;

namespace LINGYUN.Abp.Rcs.EntityFrameworkCore;

[ConnectionStringName(RcsDbProterties.ConnectionStringName)]
public class RcsDbContext : AbpDataProtectionDbContext<RcsDbContext>, IRcsDbContext
{
    public DbSet<Book> Books { get; set; }

    public DbSet<Author> Authors { get; set; }


    public RcsDbContext(DbContextOptions<RcsDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.EnableSensitiveDataLogging();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ConfigureRcs(); ;
    }
}
