using Volo.Abp;

namespace LINGYUN.Abp.Rcs.Authors;
public class AuthorAlreadyExistsException : BusinessException
{
    public AuthorAlreadyExistsException(string name)
        : base(RcsErrorCodes.Author.AuthorAlreadyExists)
    {
        WithData("Name", name);
    }
}
