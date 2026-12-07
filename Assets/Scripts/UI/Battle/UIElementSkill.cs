using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIElementSkill : MonoBehaviour
{
    [SerializeField]
    private Button _btn;
    [SerializeField]
    private Image _icon;
    [SerializeField]
    private TextMeshProUGUI _txtName;

    public event Action onClick;

    private void Awake()
    {
        _btn.onClick.AddListener(() => onClick?.Invoke());
    }

    public void SetPreview(bool usable, Color color, string label)
    {
        _btn.interactable = usable;
        _icon.color = color;
        _txtName.text = label;
    }
}