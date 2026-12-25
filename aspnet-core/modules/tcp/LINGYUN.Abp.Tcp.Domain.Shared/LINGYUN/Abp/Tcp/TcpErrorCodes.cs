namespace LINGYUN.Abp.Tcp;
public static class TcpErrorCodes
{
    public const string Namespace = "Tcp";

    public static class Author
    {
        public const string Prefix = Namespace + ":00";
        /// <summary>
        /// 作者 {Name} 已经存在!
        /// </summary>
        public const string AuthorAlreadyExists = Prefix + "001";
    }
}
