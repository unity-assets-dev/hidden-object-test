using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public enum ItemDisplayType { Icon, Text }

[Serializable]
public class ItemDisplay {
    public bool available;
    public string id;
    public Sprite sprite;
    public Vector2 position;
    public Sprite spriteIcon;
}

public class ObjectMap : ScriptableObject {
    
    [SerializeField] private Sprite _background;
    [SerializeField] private Sprite _layout;
    
    [SerializeField] private HiddenObjectItem _prefab;
    [SerializeField] private ItemDisplayType _type;
    [SerializeField] private int _roundTimer = 120;
    
    [SerializeField] private ItemDisplay[] _items;
    
    private ItemDisplay[] _selected;
    public int Timer => _roundTimer;
    public ItemDisplay[] Selected => _selected;
    public ItemDisplayType DisplayType => _type;

    public bool RoundCompleted => _selected.Length == 0;
    
    public void Mark(ItemDisplay config) {
        _selected = _selected.Where(s => s.id != config.id).ToArray();
    }
    
    public bool TryGetSelection(string id, out ItemDisplay item) {
        item = Selected.FirstOrDefault(x => x.id == id);

        return item != null;
    }

    private void AssignSources(Sprite background, Sprite layout, HiddenObjectItem prefab, ItemDisplay[] items) {
        _background = background;
        _layout = layout;
        _prefab = prefab;
        _items = items;
    }
    
    public HiddenObjectItem[] Load(Transform holder, SpriteRenderer background, Action<HiddenObjectItem> onClick) {
        var result = new HashSet<HiddenObjectItem>();
        background.sprite = _background;

        _items
            .Where(x => x.available)
            .EachNonAlloc(x => {
                var instance = Instantiate(_prefab, holder);
                instance.Restore(x);
                instance.OnClick(onClick);
                result.Add(instance);
            });
        
        return result.ToArray();
    }

    public void Select(int count) {
        _selected = _items.Shuffle().Take(count).ToArray();
    }
    
#if UNITY_EDITOR
    public static ObjectMap Create(Sprite background, Sprite layout, HiddenObjectItem prefab, ItemDisplay[] items) {
        var instance = CreateInstance<ObjectMap>();
        
        instance.AssignSources(background, layout, prefab, items);
        
        AssetDatabase.CreateAsset(instance, "Assets/Resources/Layouts/ObjectMap.asset");
        AssetDatabase.SaveAssets();
        return instance;
    }
#endif

    
}