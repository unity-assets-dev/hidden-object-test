using System;
using System.Linq;
using Object = UnityEngine.Object;

public interface IScreenHandler {
    IScreenCallback Show();
}

public interface IApplicationService {}

public interface IScreenCallback {
    IScreenCallback OnShow(Action complete);
    IScreenCallback OnHide(Action complete);
    IScreenCallback Hide();
    
    T GetScreenWithCast<T>() where T : PopupMenuScreen;
}

public class Stateless : IApplicationService {
    
    private static Stateless _instance;
    
    private readonly PopupMenuScreen[] _screens;

    public Stateless() {
        // TODO: Bad Hack
        _instance = this;
        _screens = Object.FindObjectsOfType<PopupMenuScreen>(true);
    }

    public static IScreenHandler Get<TScreen>() where TScreen : PopupMenuScreen {
        var screen = _instance._screens.FirstOrDefault(s => s.GetType() == typeof(TScreen));

        return new ScreenDriver(screen);
    }
    
    
    private class ScreenDriver : IScreenHandler, IScreenCallback {
        private readonly PopupMenuScreen _screen;
        private Action _onShowComplete;
        private Action _onHideComplete;

        public ScreenDriver(PopupMenuScreen screen) {
            _screen = screen;
        }

        public ScreenDriver(PopupMenuScreen screen, Action onShowComplete, Action onHideComplete) {
            _screen = screen;
            _onShowComplete = onShowComplete;
            _onHideComplete = onHideComplete;
        }

        public T GetScreenWithCast<T>() where T : PopupMenuScreen => _screen as T; 

        public IScreenCallback Show() {
            _screen.Show(_onShowComplete);

            return this;
        }

        public IScreenCallback OnShow(Action complete) {
            _onShowComplete = complete;
            return this;
        }

        public IScreenCallback OnHide(Action complete) {
            _onHideComplete = complete;
            return this;
        }

        public IScreenCallback Hide() {
            _screen.Hide(_onHideComplete);

            return this;
        }
    }
}
