using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class HiddenObjectItem : MonoBehaviour {
    
    [SerializeField] private SpriteRenderer _renderer;
    
    private Action<HiddenObjectItem> _onClick;
    private ItemDisplay _config;
    public ItemDisplay Config() => _config;

    public void Apply(Sprite sprite, Sprite icon, Vector2 offset) {
        name = $"{sprite.name}";
        
        _renderer.sprite = sprite;
        transform.position = sprite.textureRect.center * .02f - offset * .01f;

        _config = new ItemDisplay() {
            name = sprite.name,
            available = true,
            position = transform.position,
            sprite = sprite,
            spriteIcon = icon
        };
    }

    public void Done() {
        _renderer.enabled = false;
    }

    public void Restore(ItemDisplay item) {
        _config = item;
        name = item.name;
        
        _renderer.sprite = item.sprite;
        transform.position = item.position;
    }

    public void OnClick(Action<HiddenObjectItem> onClick) => _onClick = onClick;

    private void OnMouseDown() => _onClick?.Invoke(this);

    public void OnPointerClick(PointerEventData e) => _onClick?.Invoke(this);
}