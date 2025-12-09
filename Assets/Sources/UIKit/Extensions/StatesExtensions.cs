using System;
using System.Collections;
using PrimeTween;
using UnityEngine;
using Object = UnityEngine.Object;

public static class StatesExtensions
{
    public static IButtonCommand AsCommand(this Action action) => ButtonCommand.Create(action);

    public static void OnButtonAction<TButton>(this MenuScreen screen, Action onTouch) where TButton : ButtonElement {
        screen.OnButtonClick<TButton>(onTouch.AsCommand());
    }
    
    public static void SafeExit(this IScreenState state, Action complete)
    {
        if (state != null)
        {
            state.Exit(complete);
            return;
        }

        complete?.Invoke();
    }

    public static void SafeEnter(this IScreenState state, Action complete)
    {
        if (state != null)
        {
            state.Enter(complete);
            return;
        }

        complete?.Invoke();
    }
    
    public static void SafeSuspend(this IScreenState state, Action complete)
    {
        if (state != null)
        {
            state.Sleep(false, complete);
            return;
        }

        complete?.Invoke();
    }
    
    public static void SafeResume(this IScreenState state, Action complete)
    {
        if (state != null)
        {
            state.Sleep(true, complete);
            return;
        }

        complete?.Invoke();
    }
}

public static class Delay {
    
    private static MonoBehaviour _mono;
    
    private static MonoBehaviour Mono => _mono ?? (_mono = Object.FindObjectOfType<AppEntry>());

    public static Coroutine PlayCoroutine(this IEnumerator task) => Mono.StartCoroutine(task);

    public static void StopCoroutine(this Coroutine task) {
        if(task != null)
            Mono.StopCoroutine(task);
    }

    public static Sequence Execute(float time, IButtonCommand command) => Execute(time, command.Execute);
    public static Sequence Execute(float time, Action onComplete) {
        return DOTween
            .Sequence()
            .AppendInterval(time)
            .OnComplete(() => onComplete?.Invoke())
            .Play();
    }
    
    public static Sequence Each(int time, Action<int> onTime) {
        var sequence = DOTween.Sequence();

        var counter = time;

        while (counter >= 0) {
            counter -= 1;
            var value = counter;
            sequence
                .Append(DOVirtual.DelayedCall(1, () => onTime?.Invoke(value)));
        }
        
        return sequence.Play();
    }
}