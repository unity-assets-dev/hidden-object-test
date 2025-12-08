using System;

public interface IObservableField<T> {
    T Value { get; set; }

    void Set(T value);

    event Action<T> Changed;
    event Action<IObservableField<T>> Lookup;
    void UpdateWithoutNotify(T state);

    bool IsSet();
}

public class ObservableField<T> : IObservableField<T> {
    private readonly bool _notifyOnSubscription;
    private readonly bool _updateAlways;

    private T _value;
    private event Action<T> _changed;

    public T Value {
        get => _value;
        set {
            if (value == null || !value.Equals(_value) || _updateAlways) {
                _value = value;
                _changed?.Invoke(_value);
                
                Lookup?.Invoke(this);
            }
        }
    }
    public void Set(T value) => Value = value;

    public event Action<T> Changed {
        add {
            _changed += value;
            
            if(_notifyOnSubscription)
                value?.Invoke(_value);
        }

        remove => _changed -= value;
    }
    public event Action<IObservableField<T>> Lookup;
    public void UpdateWithoutNotify(T state) => _value = state;
    public bool IsSet() => _value != null;

    public ObservableField() {}

    public ObservableField(T defaults, bool updateAlways = true, bool notify = true) {
        _value = defaults;
        _updateAlways = updateAlways;
        _notifyOnSubscription = notify;
    }

    public static IObservableField<T> CreateInstance(T defaults, bool updateAlways = false, bool notify = true) => new ObservableField<T>(defaults, updateAlways, notify);
}
