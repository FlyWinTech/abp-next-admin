using Elsa.Studio;
using Elsa.Studio.Contracts;
using Elsa.Studio.Models;
using LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Components;
using LINGYUN.Abp.ElsaNext.RobotTasks.UIHints;
using Microsoft.AspNetCore.Components;

namespace LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Handlers;

public class RobotTaskPickerHandler : IUIHintHandler
{
    public bool GetSupportsUIHint(string uiHint) => uiHint is RobotTasksUIHints.RobotTaskPicker;

    public string UISyntax => WellKnownSyntaxNames.Object;

    public RenderFragment DisplayInputEditor(DisplayInputEditorContext context)
    {
        return builder =>
        {
            builder.OpenComponent(0, typeof(RobotTaskPicker));
            builder.AddAttribute(1, nameof(RobotTaskPicker.EditorContext), context);
            builder.CloseComponent();
        };
    }
}
