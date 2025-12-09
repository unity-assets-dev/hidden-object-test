public class PlayGameState : ScreenState<PlayGameScreen>, IScreenState {

    public PlayGameState(IPresenter[] presenters, PlayGameScreen view) : base(presenters, view) {}

}

[PresenterOf(typeof(PlayGameState))]
public class PlayGamePresenter : IPresenter {

    private readonly PlayGameScreen _screen;
    private readonly IButtonCommand _exitGameCommand;
    private readonly IButtonCommand _exitGameConfirmationCommand;
    private readonly IButtonCommand _gameFailedCommand;
    private readonly IButtonCommand _gameCompletedCommand;

    public PlayGamePresenter(IAppStates states, PlayGameScreen screen) {
        _screen = screen;

        _exitGameCommand = states.CreateBindings<ExitGameState>();
        _gameFailedCommand = states.CreateBindings<GameFailedState>();
        _gameCompletedCommand = states.CreateBindings<GameCompletedState>();
        _exitGameConfirmationCommand = ExitGameState.RequestConfirmation(_exitGameCommand);
    }
    
    public void Enter() {
        
        _screen.ListenForTimer(120, OnTimerChanged);
        // TODO: Resolve game scene config;
        // TODO: Handle user selection over hidden objects;
        _screen.HandleResult();
        
        _screen.OnButtonClick<ExitGameButton>(_exitGameConfirmationCommand);
    }

    private void OnTimerChanged(int second) {
        if (second <= 0) {
            _gameFailedCommand.Execute();
        }
    }

    public void Exit() {
        // TODO: Clean up the scene
        _screen.Dispose();
    }

}