using Volo.Abp.Application.Dtos;

namespace LINGYUN.Abp.Rcs.Books;

public class BookGetListInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
