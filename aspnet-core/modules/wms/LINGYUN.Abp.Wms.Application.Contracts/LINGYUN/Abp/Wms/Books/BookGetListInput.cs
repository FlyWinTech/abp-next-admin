using Volo.Abp.Application.Dtos;

namespace LINGYUN.Abp.Wms.Books;

public class BookGetListInput : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
