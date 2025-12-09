using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class PlayGameScreen : MenuScreen {
    [SerializeField] private TMP_Text _timerField;
    [SerializeField] private HiddenObjectView _viewPrefab;

    private readonly HashSet<HiddenObjectView> _items = new();
    
    private Coroutine _timerTask;

    
    public void ListenForTimer(int seconds, Action<int> onTimer) {
        if (seconds <= 0) return;
        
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

    public void PresentItems(ItemDisplay[] items, ItemDisplayType type) {
        items.EachNonAlloc(AppendItem);
        
        return;
        void AppendItem(ItemDisplay item) {
            var instance = Instantiate(_viewPrefab, _viewPrefab.transform.parent);
            instance.Assign(item, type);
            instance.gameObject.SetActive(true);
            _items.Add(instance);
        }
    }

    public bool TryGetItem(string itemName, out HiddenObjectView view) {
        view = _items.FirstOrDefault(x => x.name == itemName);
        
        return view != null;
    }
    
    public void Dispose() {
        _timerTask.StopCoroutine();

        _items.Each(DestroyItem);

        return;

        void DestroyItem(HiddenObjectView view) {
            _items.Remove(view);
            Destroy(view.gameObject);
        }
    }
}