using System;

public static class ElementsExtensions {

    public interface IBindingHandler {
        void ExecuteHandle(Action onComplete);
    }
    
    public static IButtonCommand CreateBindings<T>(this IAppStates states, IBindingHandler handler = null) where T: class, IScreenState {
        
        if(handler != null)
            return ButtonCommand.Create(() => {
                handler.ExecuteHandle(states.ChangeState<T>);
            });
        
        return ButtonCommand.Create(states.ChangeState<T>);
    }
    
    public static void OnClick<T>(this MenuScreen screen, IButtonCommand command, Action handler = null) where T: AppButton {
         screen.OnButtonClick<T>(ButtonCommand.Create(() => {
             handler?.Invoke();
             command?.Execute();
         }));       
    }
    
}
