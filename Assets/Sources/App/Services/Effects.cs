using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

public abstract class CanvasEffect : MonoBehaviour {

    public UnityEvent Complete { get; } = new();
    
    public abstract void Execute(object param);

}

public class Effects : MonoBehaviour {
    
    [SerializeField] private CanvasEffect[] _prefabs;

    private bool TryGetPrefab<T>(out T prefab) where T : CanvasEffect {
        prefab = _prefabs.OfType<T>().FirstOrDefault();
        
        return prefab != null;

    }

    public void Execute<T>(Vector3 position, object param, Action onComplete = null) where T : CanvasEffect {
        if (TryGetPrefab<T>(out var prefab)) {
            var effect = Instantiate(prefab, transform);
            effect.transform.position = position;
            effect.Complete.AddListener(() => {
                Destroy(effect.gameObject);
                onComplete?.Invoke();
            });
            effect.Execute(param);
        }
    }
    
}
