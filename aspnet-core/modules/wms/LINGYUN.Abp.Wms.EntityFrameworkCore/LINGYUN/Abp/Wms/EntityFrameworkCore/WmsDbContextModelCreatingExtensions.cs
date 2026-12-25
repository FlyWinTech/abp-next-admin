using LINGYUN.Abp.DataProtection.EntityFrameworkCore;
using LINGYUN.Abp.Wms.Authors;
using LINGYUN.Abp.Wms.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace LINGYUN.Abp.Wms.EntityFrameworkCore;
public static class WmsDbContextModelCreatingExtensions
{
    public static void ConfigureWms(
        this ModelBuilder builder,
        Action<WmsModelBuilderConfigurationOptions>? optionsAction = null)
    {
        Check.NotNull(builder, nameof(builder));

        var options = new WmsModelBuilderConfigurationOptions(
            WmsDbProterties.DbTablePrefix,
            WmsDbProterties.DbSchema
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
