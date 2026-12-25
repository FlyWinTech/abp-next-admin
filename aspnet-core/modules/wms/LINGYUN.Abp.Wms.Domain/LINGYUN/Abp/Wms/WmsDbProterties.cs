namespace LINGYUN.Abp.Wms;
public static class WmsDbProterties
{
    public static string DbTablePrefix { get; set; } = "Wms_";

    public static string? DbSchema { get; set; } = null;


    public const string ConnectionStringName = "Wms";
}
