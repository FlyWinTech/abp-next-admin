using LINGYUN.Abp.Wms.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace LINGYUN.Abp.Wms.Permissions;
public class WmsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var WmsGroup = context.AddGroup(WmsPermissions.GroupName, L("Permission:Wms"));

        var booksPermission = WmsGroup.AddPermission(WmsPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(WmsPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(WmsPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(WmsPermissions.Books.Delete, L("Permission:Books.Delete"));
        booksPermission.AddChild(WmsPermissions.Books.Export, L("Permission:Books.Export"));
        booksPermission.AddChild(WmsPermissions.Books.Import, L("Permission:Books.Import"));

        var authorsPermission = WmsGroup.AddPermission(
            WmsPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(
            WmsPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(
            WmsPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(
            WmsPermissions.Authors.Delete, L("Permission:Authors.Delete"));

    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<WmsResource>(name);
    }
}
