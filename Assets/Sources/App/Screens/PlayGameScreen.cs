using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class PlayGameScreen : MenuScreen {
    [SerializeField] private TMP_Text _timerField;
    private Coroutine _timerTask;

    public void HandleResult() {
        
    }
    
    public void ListenForTimer(int seconds, Action<int> onTimer) {
        onTimer?.Invoke(seconds);
        
        _timerTask = StartCounting().PlayCoroutine();
        
        return;

        IEnumerator StartCounting() {
            var waitSeconds = new WaitForSeconds(1);
            var counter = seconds;

            while (counter > 0) {
                yield return waitSeconds;
                counter--;
                onTimer?.Invoke(counter);
                
                _timerField.text = FormatSeconds(counter);
            }
        }

        string FormatSeconds(int s) {
            var min = s / 60;
            var sec = s % 60;
            
            return $"{min}:{sec:00}";
        }
    }

    public void Dispose() {
        _timerTask.StopCoroutine();
    }

    
}