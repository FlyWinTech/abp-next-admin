using LINGYUN.Abp.DataProtection.EntityFrameworkCore;
using LINGYUN.Abp.Rcs.Authors;
using LINGYUN.Abp.Rcs.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace LINGYUN.Abp.Rcs.EntityFrameworkCore;
public static class RcsDbContextModelCreatingExtensions
{
    public static void ConfigureRcs(
        this ModelBuilder builder,
        Action<RcsModelBuilderConfigurationOptions>? optionsAction = null)
    {
        Check.NotNull(builder, nameof(builder));

        var options = new RcsModelBuilderConfigurationOptions(
            RcsDbProterties.DbTablePrefix,
            RcsDbProterties.DbSchema
        );
        optionsAction?.Invoke(options);

        builder.Entity<Book>(b =>
        {
            b.ToTable(options.TablePrefix + "Books", options.Schema);
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Name).IsRequired().HasMaxLength(128);

            // ADD THE MAPPING FOR THE RELATION
            b.HasOne<Author>().WithMany().HasForeignKey(x => x.AuthorId).IsRequired();
        });

        builder.Entity<Author>(b =>
        {
            b.ToTable(options.TablePrefix + "Authors", options.Schema);

            b.ConfigureByConvention();

            b.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(AuthorConsts.MaxNameLength);

            b.HasIndex(x => x.Name);
        });

        builder.ConfigureEntityAuth<Book, Guid, BookAuth>();
    }
}
