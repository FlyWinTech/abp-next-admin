using Volo.Abp.Application.Dtos;

namespace LINGYUN.Abp.Rcs.Authors;
public class GetAuthorListDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}