using LINGYUN.Abp.DataProtection.Models;
using LINGYUN.Abp.Rcs.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Content;

namespace LINGYUN.Abp.Rcs.Books;

[Controller]
[Authorize(RcsPermissions.Books.Default)]
[RemoteService(Name = RcsRemoteServiceConsts.RemoteServiceName)]
[Area(RcsRemoteServiceConsts.ModuleName)]
[Route($"api/{RcsRemoteServiceConsts.ModuleName}/books")]
public class BookController : AbpControllerBase, IBookAppService
{
    private readonly IBookAppService _service;

    public BookController(IBookAppService service)
    {
        _service = service;
    }

    [HttpPost]
    [Authorize(RcsPermissions.Books.Create)]
    public virtual Task<BookDto> CreateAsync(CreateBookDto input)
    {
        return _service.CreateAsync(input);
    }

    [HttpDelete]
    [Route("{id}")]
    [Authorize(RcsPermissions.Books.Delete)]
    public virtual Task DeleteAsync(Guid id)
    {
        return _service.DeleteAsync(id);
    }

    [HttpPost]
    [Route("import")]
    public virtual Task ImportAsync([FromForm] BookImportInput input)
    {
        return _service.ImportAsync(input);
    }

    [HttpGet]
    [Route("export")]
    public virtual Task<IRemoteStreamContent> ExportAsync(BookExportListInput input)
    {
        return _service.ExportAsync(input);
    }

    [HttpGet]
    [Route("{id}")]
    public virtual Task<BookDto> GetAsync(Guid id)
    {
        return _service.GetAsync(id);
    }

    [HttpGet]
    [Route("lookup")]
    public virtual Task<ListResultDto<AuthorLookupDto>> GetAuthorLookupAsync()
    {
        return _service.GetAuthorLookupAsync();
    }

    [HttpGet]
    public virtual Task<PagedResultDto<BookDto>> GetListAsync(BookGetListInput input)
    {
        return _service.GetListAsync(input);
    }

    [HttpPut]
    [Route("{id}")]
    [Authorize(RcsPermissions.Books.Edit)]
    public virtual Task<BookDto> UpdateAsync(Guid id, UpdateBookDto input)
    {
        return _service.UpdateAsync(id, input);
    }

    [HttpGet]
    [Route("entity")]
    public virtual Task<EntityTypeInfoModel> GetEntityRuleAsync(EntityTypeInfoGetModel input)
    {
        return _service.GetEntityRuleAsync(input);
    }
}
