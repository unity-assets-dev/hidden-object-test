using System;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public enum ItemDisplayType { Icon, Text }

public enum ItemDetectionType { Order, Any}

[Serializable]
public class ItemDisplay {
    public bool available;
    public string name;
    public Sprite sprite;
    public Vector2 position;
    public Sprite spriteIcon;
}

public class ObjectMap : ScriptableObject {
    
    [SerializeField] private Sprite _background;
    [SerializeField] private Sprite _layout;
    [SerializeField] private Sprite _icons;
    
    [SerializeField] private HiddenObjectItem _prefab;
    [SerializeField] private ItemDisplayType _type;
    [SerializeField] private ItemDetectionType _detectionOrder;
    [SerializeField] private int _roundTimer = 120;
    
    [Label("--- Hidden Objects Items ---")]
    [SerializeField] private ItemDisplay[] _items;
    
    private ItemDisplay[] _selected;
    public int Timer => _roundTimer;
    public ItemDisplay[] Selected => _selected;
    public ItemDisplayType DisplayType => _type;

    public bool RoundCompleted => _selected.Length == 0;
    public Sprite Background => _background;
    public Sprite Layout => _layout;
    public Sprite Icons => _icons;
    public HiddenObjectItem ItemPrefab => _prefab;

    public void Mark(ItemDisplay config) => _selected = _selected.Where(s => s.name != config.name).ToArray();

    public bool TryGetSelection(string id, out ItemDisplay item) {
        item = null;

        if (_detectionOrder == ItemDetectionType.Any)
            item = Selected.FirstOrDefault(x => x.name == id);
        else if (Selected[0].name == id) 
            item = Selected[0];

        return item != null;
    }

    private void AssignSources(Sprite background, Sprite layout, Sprite icons, HiddenObjectItem prefab, ItemDisplay[] items) {
        _background = background;
        _layout = layout;
        _icons = icons;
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

    public void Select(int count) => _selected = _items.Where(x => x.available).Shuffle().Take(count).ToArray();

#if UNITY_EDITOR
    private bool AssignedToEdit() => _background != null && _layout != null && _icons != null && _prefab != null;
    
    
    [Button("Fill Background, Layout, Icons and Prefab to Edit"), HideIf(nameof(AssignedToEdit))] 
    private void Empty() {}
    
    
    [Button, ShowIf(nameof(AssignedToEdit))]
    private void Edit() {
        var mapping = FindObjectOfType<ObjectMapping>();

        mapping.EditorLoad(this);

        Selection.activeGameObject = mapping.gameObject;
    }
    
    public static ObjectMap Create(Sprite background, Sprite layout, Sprite icons, HiddenObjectItem prefab, ItemDisplay[] items) {
        var instance = CreateInstance<ObjectMap>();
        
        instance.AssignSources(background, layout, icons, prefab, items);
        
        AssetDatabase.CreateAsset(instance, $"Assets/Resources/Layouts/{background.name}.asset");
        AssetDatabase.SaveAssets();
        return instance;
    }
#endif

    
}