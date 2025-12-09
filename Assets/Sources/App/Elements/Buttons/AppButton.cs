using System;
using NaughtyAttributes;
using TMPro;
using UnityEngine;

public abstract class AppButton : ButtonElement {
    
    [SerializeField, HideInInspector] private TMP_Text _captionField;
    [SerializeField] private string _captionId;
    [SerializeField] private KeyCode _keyCode;
    
    protected override void OnValidateElement() {
        _captionField = GetComponentInChildren<TMP_Text>();
    }

    private void LateUpdate() {
        if (_keyCode != KeyCode.None && Input.GetKeyDown(_keyCode)) {
            _command.Execute();
        }
    }

    protected override void OnElementShow() {
        // AppLocalization.Translate();
        _captionField.text = _captionId;
    }

    [Button]
    private void SetCaptionId() => OnElementShow();
}
