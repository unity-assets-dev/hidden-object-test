public class GameFailedState : ScreenState<GameFailedScreen>, IScreenState {

    public GameFailedState(IPresenter[] presenters, GameFailedScreen view) : base(presenters, view) {}
    
}

[PresenterOf(typeof(GameFailedState))]
public class GameFailedPresenter : IPresenter {
    private readonly GameFailedScreen _screen;
    
    private readonly IButtonCommand _restartGameCommand;
    private readonly IButtonCommand _exitGameCommand;
    private readonly IButtonCommand _requestGameCommand;

    public GameFailedPresenter(IAppStates states, GameFailedScreen screen) {
        _screen = screen;

        _restartGameCommand = ButtonCommand.Create(states.ChangeState<PlayGameState>);
        _exitGameCommand = states.CreateBindings<ExitGameState>();
        _requestGameCommand = ExitGameState.RequestConfirmation(_exitGameCommand);
    }
    
    public void Enter() {
        _screen.OnButtonClick<ConfirmChoiceButton>(_restartGameCommand);
        _screen.OnButtonClick<CancelChoiceButton>(_requestGameCommand);
    }
    
    public void Exit() {
        
    }
}