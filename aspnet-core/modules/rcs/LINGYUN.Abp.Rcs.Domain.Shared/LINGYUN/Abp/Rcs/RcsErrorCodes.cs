namespace LINGYUN.Abp.Rcs;
public static class RcsErrorCodes
{
    public const string Namespace = "Rcs";

    public static class Author
    {
        public const string Prefix = Namespace + ":00";
        /// <summary>
        /// 作者 {Name} 已经存在!
        /// </summary>
        public const string AuthorAlreadyExists = Prefix + "001";
    }
}
