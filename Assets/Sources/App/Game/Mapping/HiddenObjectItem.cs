using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.EventSystems;

public class HiddenObjectItem : MonoBehaviour {
    
    [SerializeField] private SpriteRenderer _renderer;
    private Action<HiddenObjectItem> _onClick;

    public ItemDisplay CreateConfig() =>
        new() {
            id = name,
            available = true,
            position = transform.position,
            sprite = _renderer.sprite,
        };

    public void Apply(Sprite sprite, Vector2 offset) {
        name = $"{sprite.name}";
        
        _renderer.sprite = sprite;
        transform.position = sprite.textureRect.center * .02f - offset * .01f;
    }

    public void Restore(ItemDisplay item) {
        name = item.id;
        
        _renderer.sprite = item.sprite;
        transform.position = item.position;
    }

    public void PopIt(Vector2 position, Action onComplete) {
        // TODO: Highlight also
        try {
            DOTween
                .Sequence()
                .Append(transform.DOScale(Vector3.one * 1.2f, .5f))
                .Append(transform.DOScale(Vector3.one * .5f, .25f))
                .Join(transform.DOMove(position, .25f))
                .Join(_renderer.DOFade(0f, .25f))
                .AppendCallback(onComplete)
                .Play();
        }
        catch (Exception _) {
            Debug.LogWarning($"Exception while a PopIt {name} animation running.");
            onComplete?.Invoke();
        }
        
    }

    public void OnClick(Action<HiddenObjectItem> onClick) => _onClick = onClick;

    private void OnMouseDown() => _onClick?.Invoke(this);

    public void OnPointerClick(PointerEventData e) => _onClick?.Invoke(this);
}