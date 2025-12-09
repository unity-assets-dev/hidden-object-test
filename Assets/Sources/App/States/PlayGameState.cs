using System.Collections;
using System.Linq;
using UnityEngine;

public class PlayGameState : ScreenState<PlayGameScreen>, IScreenState {

    public PlayGameState(IPresenter[] presenters, PlayGameScreen view) : base(presenters, view) {}

}

[PresenterOf(typeof(PlayGameState))]
public class PlayGamePresenter : IPresenter {
    private readonly ObjectMap[] _maps;
    private readonly Effects _effects;
    private readonly ObjectMapping _factory;
    private readonly PlayGameScreen _screen;
    private readonly IButtonCommand _exitGameCommand;
    private readonly IButtonCommand _exitGameConfirmationCommand;
    private readonly IButtonCommand _gameFailedCommand;
    private readonly IButtonCommand _gameCompletedCommand;
    
    private ObjectMap _map;

    public PlayGamePresenter(IAppStates states, ObjectMap[] maps, Effects effects, ObjectMapping factory, PlayGameScreen screen) {
        _maps = maps;
        _effects = effects;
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
        if (_map.TryGetSelection(item.name, out var config) && _screen.TryGetItem(item.name, out var view)) {
            item.Done();
            
            _effects
                .Execute<PopItEffect>(item.transform.WorldToScreen(), PopItConfig.Create(config, view.transform), () => OnCompleteItem(config, view));
        }

        void OnCompleteItem(ItemDisplay itemConfig, HiddenObjectView itemView) {
            // TODO: Add score for example or send stats;
            _map.Mark(itemConfig);
            itemView.Complete();
            
            if(_map.RoundCompleted) FinishGame().PlayCoroutine();
        }

        IEnumerator FinishGame() {
            yield return new WaitForSeconds(1f);
            _gameCompletedCommand.Execute();
        }
    }

    private void OnTimerChanged(int second) {
        if (second <= 0) {
            _gameFailedCommand.Execute();
        }
    }

    public void Exit() {
        // TODO: Clean up the scene
        _factory.Dispose();
        _screen.Dispose();
    }

}