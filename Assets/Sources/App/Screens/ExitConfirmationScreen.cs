using System;

public class ExitConfirmationScreen : PopupMenuScreen {

    public static void Handle(Action<bool> onResult) {
        var handler = Stateless
            .Get<ExitConfirmationScreen>()
            .Show();
        var screen = handler.GetScreenWithCast<ExitConfirmationScreen>();

        screen.OnButtonClick<ConfirmChoiceButton>(ButtonCommand.Create(() => Select(true)));
        screen.OnButtonClick<CancelChoiceButton>(ButtonCommand.Create(() => Select(false)));
        void Select(bool choice) {
            handler.Hide();
            
            onResult?.Invoke(choice);;
        }
    }
}