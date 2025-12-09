using System.Linq;
using UnityEngine;

public class PlayGameState : ScreenState<PlayGameScreen>, IScreenState {

    public PlayGameState(IPresenter[] presenters, PlayGameScreen view) : base(presenters, view) {}

}

[PresenterOf(typeof(PlayGameState))]
public class PlayGamePresenter : IPresenter {
    private readonly ObjectMap[] _maps;
    private readonly ObjectMapping _factory;
    private readonly PlayGameScreen _screen;
    private readonly IButtonCommand _exitGameCommand;
    private readonly IButtonCommand _exitGameConfirmationCommand;
    private readonly IButtonCommand _gameFailedCommand;
    private readonly IButtonCommand _gameCompletedCommand;
    
    private ObjectMap _map;

    public PlayGamePresenter(IAppStates states, ObjectMap[] maps, ObjectMapping factory, PlayGameScreen screen) {
        _maps = maps;
        _factory = factory;
        _screen = screen;

        _exitGameCommand = states.CreateBindings<ExitGameState>();
        _gameFailedCommand = states.CreateBindings<GameFailedState>();
        _gameCompletedCommand = states.CreateBindings<GameCompletedState>();
        _exitGameConfirmationCommand = ExitGameState.RequestConfirmation(_exitGameCommand);
    }
    
    public void Enter() {
        _map = _maps.Shuffle().FirstOrDefault();
        
        _factory.LoadLevel(_map, OnItemSelected);
        _screen.PresentItems(_map.Selected, _map.DisplayType);
        _screen.ListenForTimer(_map.Timer, OnTimerChanged);
        
        _screen.OnButtonClick<ExitGameButton>(_exitGameConfirmationCommand);
    }

    private void OnItemSelected(HiddenObjectItem item) {
        if (_map.TryGetSelection(item.name) && _screen.TryGetItem(item.name, out var view)) {
            item.PopIt(view.transform.AsScreen(), () => {
                view.Complete();
            });
        }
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