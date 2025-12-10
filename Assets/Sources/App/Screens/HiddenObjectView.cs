using PrimeTween;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HiddenObjectView : MonoBehaviour {
    
    [SerializeField] private Image _iconField;
    [SerializeField] private TMP_Text _nameField;
    [SerializeField] private Image _completionMark;
    
    public void Assign(ItemDisplay item, ItemDisplayType type) {
        name = item.name;
        
        _iconField.gameObject.SetActive(type == ItemDisplayType.Icon);
        _nameField.gameObject.SetActive(type == ItemDisplayType.Text);

        _iconField.sprite = item.spriteIcon;
        _nameField.text = item.name;
        
        _completionMark.enabled = false;
    }

    public void Complete() {
        _completionMark.enabled = true;
        DOTween
            .Sequence()
            .Append(transform.DOPunchScale(Vector3.one * 1.2f, .2f))
            .Play();
    }
}