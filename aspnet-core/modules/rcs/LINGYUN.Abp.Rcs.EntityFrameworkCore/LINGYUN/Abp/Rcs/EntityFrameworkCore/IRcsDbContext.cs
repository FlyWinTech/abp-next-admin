using LINGYUN.Abp.Rcs.Authors;
using LINGYUN.Abp.Rcs.Books;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace LINGYUN.Abp.Rcs.EntityFrameworkCore;

[ConnectionStringName(RcsDbProterties.ConnectionStringName)]
public interface IRcsDbContext : IEfCoreDbContext
{
    DbSet<Book> Books { get; }

    DbSet<Author> Authors { get; }
}
