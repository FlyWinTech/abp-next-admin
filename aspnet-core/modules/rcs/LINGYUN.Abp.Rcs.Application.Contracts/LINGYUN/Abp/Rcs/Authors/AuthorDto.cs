using System;
using Volo.Abp.Application.Dtos;

namespace LINGYUN.Abp.Rcs.Authors;
public class AuthorDto : EntityDto<Guid>
{
    public string Name { get; set; } = default!;

    public DateTime BirthDate { get; set; }

    public string? ShortBio { get; set; }
}
