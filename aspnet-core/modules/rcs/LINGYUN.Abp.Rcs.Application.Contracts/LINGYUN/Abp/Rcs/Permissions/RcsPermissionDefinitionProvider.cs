using LINGYUN.Abp.Rcs.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;

namespace LINGYUN.Abp.Rcs.Permissions;
public class RcsPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var RcsGroup = context.AddGroup(RcsPermissions.GroupName, L("Permission:Rcs"));

        var booksPermission = RcsGroup.AddPermission(RcsPermissions.Books.Default, L("Permission:Books"));
        booksPermission.AddChild(RcsPermissions.Books.Create, L("Permission:Books.Create"));
        booksPermission.AddChild(RcsPermissions.Books.Edit, L("Permission:Books.Edit"));
        booksPermission.AddChild(RcsPermissions.Books.Delete, L("Permission:Books.Delete"));
        booksPermission.AddChild(RcsPermissions.Books.Export, L("Permission:Books.Export"));
        booksPermission.AddChild(RcsPermissions.Books.Import, L("Permission:Books.Import"));

        var authorsPermission = RcsGroup.AddPermission(
            RcsPermissions.Authors.Default, L("Permission:Authors"));
        authorsPermission.AddChild(
            RcsPermissions.Authors.Create, L("Permission:Authors.Create"));
        authorsPermission.AddChild(
            RcsPermissions.Authors.Edit, L("Permission:Authors.Edit"));
        authorsPermission.AddChild(
            RcsPermissions.Authors.Delete, L("Permission:Authors.Delete"));

    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<RcsResource>(name);
    }
}
