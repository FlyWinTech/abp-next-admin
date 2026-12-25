namespace LINGYUN.Abp.Rcs;
public static class RcsDbProterties
{
    public static string DbTablePrefix { get; set; } = "Rcs_";

    public static string? DbSchema { get; set; } = null;


    public const string ConnectionStringName = "Rcs";
}
