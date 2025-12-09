using System;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class PopItEffect : CanvasEffect {
    [SerializeField] private Image _icon;

    private void SetSizeAs(Sprite sprite) {
        var rect = (RectTransform)_icon.transform;
        rect.sizeDelta = sprite.rect.size;
    }

    private void PopIt(Sprite icon, Vector2 position, Action onComplete) {
        SetSizeAs(icon);
        _icon.sprite = icon;
        
        try {
            DOTween
                .Sequence()
                .Append(transform.DOScale(Vector3.one * 1.2f, .5f))
                .Append(transform.DOPunchRotation(Vector3.one * 30, .25f))
                .Append(transform.DOScale(Vector3.one * .5f, .25f))
                .Join(transform.DOMove(position, .25f))
                .Join(_icon.DOFade(0f, .25f))
                .AppendCallback(onComplete)
                .Play();
        }
        catch (Exception _) {
            Debug.LogWarning($"Exception while a PopIt {name} animation running.");
            onComplete?.Invoke();
        }
    }

    public override void Execute(object param) {
        if (param is PopItConfig item) {
            PopIt(item.config.sprite, item.position, () => {
                Complete?.Invoke();
            });
        }
    }
}

public class PopItConfig {
    public ItemDisplay config;
    public Vector2 position;

    public static PopItConfig Create(ItemDisplay config, Transform target) =>
        new() {
            config = config, position = target.position
        };
}