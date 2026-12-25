using LINGYUN.Abp.UI.Navigation;
using Volo.Abp.Data;

namespace LINGYUN.Abp.Wms.Navigation;

public class WmsNavigationDefinitionProvider : NavigationDefinitionProvider
{
    public override void Define(INavigationDefinitionContext context)
    {
        var Wms = new ApplicationMenu(
            name: "Vben5Wms",
            displayName: "演示功能",
            url: "/Wms",
            component: "",
            description: "演示功能",
            order: 999,
            icon: "carbon:Wms")
            .SetProperty("title", "abp.Wms.title");

        Wms.AddItem(
            new ApplicationMenu(
                name: "Vben5WmsBooks",
                displayName: "书籍列表",
                url: "/Wms/books",
                component: "/Wmss/books/index",
                icon: "carbon:book",
                description: "书籍列表")
            .SetProperty("title", "abp.Wms.books")
        );

        context.Add(new NavigationDefinition(Wms));
    }
}
