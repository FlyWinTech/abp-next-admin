using Volo.Abp.Application.Dtos;

namespace LINGYUN.Abp.Wms.Authors;
public class GetAuthorListDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}