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
    [SerializeField] private Sprite _icons;
    [SerializeField] private HiddenObjectItem _prefab;

    private HashSet<HiddenObjectItem> _items = new ();
    private List<HiddenObjectItem> _hiddenObjects;

    private HiddenObjectItem CreateObject(Sprite sprite, Sprite icon) {
        var instance = Instantiate(_prefab, _background.transform);
        instance.Apply(sprite, icon, _background.sprite.rect.size);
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
    public void EditorLoad(ObjectMap map) {
        _background.sprite = map.Background;
        _renderer = map.Layout;
        _icons = map.Icons;
        _prefab = map.ItemPrefab;
        
        CleanScene();
    }
    
    private Sprite[] LoadSprites(Sprite path) {
        return AssetDatabase
            .LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(path))
            .Where(s => s is Sprite)
            .Cast<Sprite>()
            .ToArray();   
    }
    
    [Button]
    private void AlignObjects() {
        CleanScene();

        var sprites = LoadSprites(_renderer);
        var icons = LoadSprites(_icons);

        _hiddenObjects = new List<HiddenObjectItem>();
        sprites.EachNonAlloc((x) => {
            var icon = icons.FirstOrDefault(y => string.Equals(y.name.Replace("Icon", ""), x.name, StringComparison.CurrentCultureIgnoreCase));
            _hiddenObjects.Add(CreateObject(x, icon));
        });

        
    }

    private bool CanSave() => _hiddenObjects != null && _hiddenObjects.Any() && _renderer && _icons && _background.sprite && _prefab;

    [Button, ShowIf(nameof(CanSave))]
    private void SaveObjects() {
        ObjectMap.Create(_background.sprite, _renderer, _icons, _prefab, _hiddenObjects.Select(item => item.Config()).ToArray());
    }

    [Button]
    private void CleanScene() {
        GetComponentsInChildren<HiddenObjectItem>().EachNonAlloc(DestroyItem);
        return;

        void DestroyItem(HiddenObjectItem item) => DestroyImmediate(item.gameObject);
    }
#endif
    
}