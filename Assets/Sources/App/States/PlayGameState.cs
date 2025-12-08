public class PlayGameState : ScreenState<PlayGameScreen>, IScreenState {

    public PlayGameState(IPresenter[] presenters, PlayGameScreen view) : base(presenters, view) {}

}

[PresenterOf(typeof(PlayGameState))]
public class PlayGamePresenter : IPresenter {

    private readonly PlayGameScreen _screen;

    public PlayGamePresenter(IAppStates states, PlayGameScreen screen) {
        _screen = screen;

    }
    
    public void Enter() {
        
    }

    public void Exit() {
        
    }

}