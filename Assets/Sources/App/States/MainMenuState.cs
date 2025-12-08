
public class MainMenuState : ScreenState<MainMenuScreen>, IScreenState {

    public MainMenuState(IPresenter[] presenters, MainMenuScreen view) : base(presenters, view) {}

}

[PresenterOf(typeof(MainMenuState))]
public class MainMenuPresenter : IPresenter {

    private readonly MainMenuScreen _screen;
    private readonly IButtonCommand _playGameCommand;
    private readonly IButtonCommand _exitGameConfirmationCommand;
    private readonly IButtonCommand _exitGameCommand;

    public MainMenuPresenter(IAppStates states, MainMenuScreen screen) {
        _screen = screen;

        // commands bind here
        _playGameCommand = states.CreateBindings<PlayGameState>();
        _exitGameCommand = states.CreateBindings<ExitGameState>();
        
        _exitGameConfirmationCommand = ExitGameState.RequestConfirmation(_exitGameCommand);
    }

    public void Enter() {
        // bind command to view here
        _screen.OnButtonClick<PlayGameButton>(_playGameCommand);
        _screen.OnButtonClick<ExitGameButton>(_exitGameConfirmationCommand);
    }

    public void Exit() {
        
    }

}