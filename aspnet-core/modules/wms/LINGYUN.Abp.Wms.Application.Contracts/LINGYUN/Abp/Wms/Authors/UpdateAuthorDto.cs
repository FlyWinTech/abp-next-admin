using System;
using System.ComponentModel.DataAnnotations;

namespace LINGYUN.Abp.Wms.Authors;
public class UpdateAuthorDto
{
    [Required]
    [StringLength(AuthorConsts.MaxNameLength)]
    public string Name { get; set; } = default!;

    [Required]
    public DateTime BirthDate { get; set; }

    public string? ShortBio { get; set; }
}
