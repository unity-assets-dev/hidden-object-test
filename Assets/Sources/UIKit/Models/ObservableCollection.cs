using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public interface IObservableCollection<T> : IEnumerable<IObservableField<T>> {

    int Count { get; }
    
    event Action Changed;
    event Action<IObservableField<T>> Updated;

    void Add(T value);
    void Remove(IObservableField<T> item);
    void AddRange(IEnumerable<T> items);
}

public class ObservableCollection<T> : IObservableCollection<T>, IDisposable {
    private readonly HashSet<IObservableField<T>> _items = new();

    public int Count => _items.Count;
    
    public event Action Changed;
    public event Action<IObservableField<T>> Updated;
    
    public void Add(T value) {
        var item = new ObservableField<T>(value, notify: false);
        item.Lookup += OnItemLookup;
        _items.Add(item);
        
        Changed?.Invoke();
    }

    private void OnItemLookup(IObservableField<T> item) => Updated?.Invoke(item);

    public void Remove(IObservableField<T> item) {
        item.Lookup -= OnItemLookup;
        _items.Remove(item);
        
        Changed?.Invoke();
    }

    public void AddRange(IEnumerable<T> items) {
        items.EachNonAlloc(Add);
    }

    public void Dispose() => _items.Each(Remove);
    
    public IEnumerator<IObservableField<T>> GetEnumerator() => _items.ToList().GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}