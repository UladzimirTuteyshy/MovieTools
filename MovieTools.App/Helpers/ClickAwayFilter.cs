namespace MovieTools.App.Helpers;

/// <summary>
/// Takes the keyboard focus away from a text field when the user clicks an empty part of the window
/// (a label, a panel, the background), as in any ordinary program.
/// </summary>
internal sealed class ClickAwayFilter : IMessageFilter
{
    private const int WmLButtonDown = 0x0201;

    public bool PreFilterMessage(ref Message m)
    {
        if (m.Msg != WmLButtonDown) return false;
        if (Control.FromHandle(m.HWnd) is not (Label or Panel or UserControl or GroupBox or Form)) return false;

        if (Form.ActiveForm is { } form && IsTyping(form, out var containers))
        {
            for (int i = containers.Count - 1; i >= 0; i--)
                containers[i].ActiveControl = null;

            form.Focus();
        }

        return false;
    }

    private static bool IsTyping(Form form, out List<ContainerControl> containers)
    {
        containers = [];
        Control? current = form;

        while (current is ContainerControl container)
        {
            containers.Add(container);
            current = container.ActiveControl;
        }

        return current is TextBoxBase or ComboBox;
    }
}