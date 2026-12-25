using LINGYUN.Abp.Wms.Authors;
using LINGYUN.Abp.Wms.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace LINGYUN.Abp.Wms.EntityFrameworkCore;

[ConnectionStringName(WmsDbProterties.ConnectionStringName)]
public interface IWmsDbContext : IEfCoreDbContext
{
    DbSet<Book> Books { get; }

    DbSet<Author> Authors { get; }
}
