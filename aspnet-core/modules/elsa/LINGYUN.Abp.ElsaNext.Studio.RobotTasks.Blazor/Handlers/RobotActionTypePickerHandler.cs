using Elsa.Studio;
using Elsa.Studio.Contracts;
using Elsa.Studio.Models;
using LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Components;
using LINGYUN.Abp.ElsaNext.RobotTasks.UIHints;
using Microsoft.AspNetCore.Components;

namespace LINGYUN.Abp.ElsaNext.Studio.RobotTasks.Blazor.Handlers;

public class RobotActionTypePickerHandler : IUIHintHandler
{
    public bool GetSupportsUIHint(string uiHint) => uiHint is RobotTasksUIHints.RobotActionTypePicker;

    public string UISyntax => WellKnownSyntaxNames.Object;

    public RenderFragment DisplayInputEditor(DisplayInputEditorContext context)
    {
        return builder =>
        {
            builder.OpenComponent(0, typeof(RobotActionTypePicker));
            builder.AddAttribute(1, nameof(RobotActionTypePicker.EditorContext), context);
            builder.CloseComponent();
        };
    }
}
