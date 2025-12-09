public class GameCompletedState : ScreenState<GameCompleteScreen>, IScreenState {

    public GameCompletedState(IPresenter[] presenters, GameCompleteScreen view) : base(presenters, view) {}
    
}

[PresenterOf(typeof(GameCompletedState))]
public class GameCompletedPresenter : IPresenter {
    private readonly GameCompleteScreen _screen;
    
    private readonly IButtonCommand _restartGameCommand;
    private readonly IButtonCommand _exitGameCommand;
    private readonly IButtonCommand _requestGameCommand;

    public GameCompletedPresenter(IAppStates states, GameCompleteScreen screen) {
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