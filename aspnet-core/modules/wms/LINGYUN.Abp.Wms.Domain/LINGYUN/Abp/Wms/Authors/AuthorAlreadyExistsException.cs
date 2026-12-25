using Volo.Abp;

namespace LINGYUN.Abp.Wms.Authors;
public class AuthorAlreadyExistsException : BusinessException
{
    public AuthorAlreadyExistsException(string name)
        : base(WmsErrorCodes.Author.AuthorAlreadyExists)
    {
        WithData("Name", name);
    }
}
