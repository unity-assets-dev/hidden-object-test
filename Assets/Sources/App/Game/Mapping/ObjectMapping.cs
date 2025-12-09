using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using NaughtyAttributes;
using UnityEditor;
#endif

public class ObjectMapping : MonoBehaviour {
    
    [SerializeField] private SpriteRenderer _background;
    [SerializeField] private Sprite _renderer;
    [SerializeField] private HiddenObjectItem _prefab;

    private HashSet<HiddenObjectItem> _items = new ();
    
    private HiddenObjectItem CreateObject(Sprite sprite) {
        var instance = Instantiate(_prefab, _background.transform);
        instance.Apply(sprite, _background.sprite.rect.size);
        return instance;
    }

    public void LoadLevel(ObjectMap map, Action<HiddenObjectItem> onClick) {
        map
            .Load(_background.transform, _background, onClick)
            .EachNonAlloc((x) => _items.Add(x));

        map.Select(3);
    }

    public void Dispose() {
        _items.Each(DestroyItem);

        return;
        void DestroyItem(HiddenObjectItem item) {
            _items.Remove(item);
            Destroy(item.gameObject);
        }
    }
    
#if UNITY_EDITOR
    // Possible to move to editor script;
    [Button]
    private void AlignObjects() {
        CleanScene();

        var sprites = AssetDatabase
            .LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(_renderer))
            .Where(s => s is Sprite)
            .Cast<Sprite>()
            .ToArray();

        var items = new List<HiddenObjectItem>();
        sprites.EachNonAlloc((x) => { items.Add(CreateObject(x)); });

        ObjectMap.Create(_background.sprite, _renderer, _prefab, items.Select(item => item.CreateConfig()).ToArray());
    }

    private void CleanScene() {
        GetComponentsInChildren<HiddenObjectItem>().EachNonAlloc(DestroyItem);
        return;

        void DestroyItem(HiddenObjectItem item) => DestroyImmediate(item.gameObject);
    }
#endif
}