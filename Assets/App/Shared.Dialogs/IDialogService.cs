using System;

namespace Shared.Dialogs
{

public interface IDialogService
{
    void Show(string message, Action onClosed);

    void Hide();
}

}
