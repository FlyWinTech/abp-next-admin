using Elsa.Studio;
using Elsa.Studio.Contracts;
using Elsa.Studio.Models;
using LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Components;
using LINGYUN.Abp.ElsaNext.RobotTasks.UIHints;
using Microsoft.AspNetCore.Components;

namespace LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Handlers;

public class NavigationPointTypePickerHandler : IUIHintHandler
{
    public bool GetSupportsUIHint(string uiHint) => uiHint is RobotTasksUIHints.NavigationPointTypePicker;

    public string UISyntax => WellKnownSyntaxNames.Object;

    public RenderFragment DisplayInputEditor(DisplayInputEditorContext context)
    {
        return builder =>
        {
            builder.OpenComponent(0, typeof(NavigationPointTypePicker));
            builder.AddAttribute(1, nameof(NavigationPointTypePicker.EditorContext), context);
            builder.CloseComponent();
        };
    }
}
