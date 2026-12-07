using DG.Tweening;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIBattleTop : MonoBehaviour
{
    [SerializeField]
    private Button _btnPause;

    [SerializeField]
    private TextMeshProUGUI _txtGold;

    [SerializeField]
    private TextMeshProUGUI _txtElementWater;
    [SerializeField]
    private TextMeshProUGUI _txtElementNature;
    [SerializeField]
    private TextMeshProUGUI _txtElementFire;
    [SerializeField]
    private Button _btnElementWater;
    [SerializeField]
    private Button _btnElementNature;
    [SerializeField]
    private Button _btnElementFire;

    [SerializeField]
    private TextMeshProUGUI _txtSynergy;
    [SerializeField]
    private TextMeshProUGUI _txtActiveSynergy;

    public event Action<ElementType> onClickElementUpgrade;

    public event Action onClickPause;

    private Tween _synergyTween;

    private void Awake()
    {
        _txtElementWater.color = ElementPalette.Get(ElementType.Water);
        _txtElementNature.color = ElementPalette.Get(ElementType.Nature);
        _txtElementFire.color = ElementPalette.Get(ElementType.Fire);
        _btnElementWater.onClick.AddListener(() => onClickElementUpgrade?.Invoke(ElementType.Water));
        _btnElementNature.onClick.AddListener(() => onClickElementUpgrade?.Invoke(ElementType.Nature));
        _btnElementFire.onClick.AddListener(() => onClickElementUpgrade?.Invoke(ElementType.Fire));

        _btnPause.onClick.AddListener(() =>
        {
            onClickPause?.Invoke();
        });
    }

    public void Initialize()
    {
        _txtSynergy.gameObject.SetActive(false);
        SetGold(0);
        SetActiveSynergies(null);
    }

    public void SetGold(int gold)
    {
        _txtGold.text = gold.ToString();
    }

    public void SetElement(ElementType type, ElementProgress progress)
    {
        string text = progress.isMax
            ? $"Lv.{progress.level} MAX"
            : $"Lv.{progress.level} {progress.count}/{progress.required}";

        switch (type)
        {
            case ElementType.Water:
                _txtElementWater.text = text;
                break;

            case ElementType.Nature:
                _txtElementNature.text = text;
                break;

            case ElementType.Fire:
                _txtElementFire.text = text;
                break;
        }

        Button button = type switch
        {
            ElementType.Water => _btnElementWater,
            ElementType.Nature => _btnElementNature,
            ElementType.Fire => _btnElementFire,
            _ => null
        };

        if (button != null)
        {
            button.interactable = progress.canLevelUp;
        }
    }

    public void ShowSynergy(string text)
    {
        _synergyTween?.Kill();

        _txtSynergy.text = text;
        _txtSynergy.gameObject.SetActive(true);
        _synergyTween = DOVirtual.DelayedCall(2f, () => _txtSynergy.gameObject.SetActive(false));
    }
    
    /// <summary> 활성 시너지 이름 목록을 갱신. 비어 있으면 숨김 </summary>
    public void SetActiveSynergies(IReadOnlyList<string> names)
    {
        if (names == null || names.Count == 0)
        {
            _txtActiveSynergy.text = string.Empty;
            _txtActiveSynergy.gameObject.SetActive(false);
            return;
        }

        _txtActiveSynergy.text = string.Join("\n", names);
        _txtActiveSynergy.gameObject.SetActive(true);
    }
}