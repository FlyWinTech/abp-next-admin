using LINGYUN.Abp.UI.Navigation;
using Volo.Abp.Data;

namespace LINGYUN.Abp.Rcs.Navigation;

public class RcsNavigationDefinitionProvider : NavigationDefinitionProvider
{
    public override void Define(INavigationDefinitionContext context)
    {
        var Rcs = new ApplicationMenu(
            name: "Vben5Rcs",
            displayName: "演示功能",
            url: "/Rcs",
            component: "",
            description: "演示功能",
            order: 999,
            icon: "carbon:Rcs")
            .SetProperty("title", "abp.Rcs.title");

        Rcs.AddItem(
            new ApplicationMenu(
                name: "Vben5RcsBooks",
                displayName: "书籍列表",
                url: "/Rcs/books",
                component: "/Rcss/books/index",
                icon: "carbon:book",
                description: "书籍列表")
            .SetProperty("title", "abp.Rcs.books")
        );

        context.Add(new NavigationDefinition(Rcs));
    }
}
