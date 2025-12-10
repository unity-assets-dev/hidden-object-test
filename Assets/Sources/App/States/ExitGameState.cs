
using UnityEngine;

public class ExitGameState : ScreenState<ExitGameScreen>, IScreenState {
    private static IButtonCommand _routeToExitCommand;

    public ExitGameState(IPresenter[] presenters, ExitGameScreen view) : base(presenters, view) {}

    public static IButtonCommand RequestConfirmation(IButtonCommand exitCommand) {
        _routeToExitCommand = exitCommand;
        return ButtonCommand.Create(OnHandleUserChoice);
    }

    private static void OnHandleUserChoice() {
        ExitConfirmationScreen.Handle((result) => {
            if (result) {
                // TODO: Saving process;
                _routeToExitCommand.Execute();
            }
        });
    }
}

[PresenterOf(typeof(ExitGameState))]
public class ExitGamePresenter : IPresenter {

    public void Enter() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void Exit() {}

}