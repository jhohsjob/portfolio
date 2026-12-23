using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


/// <summary> 화면 상단 고정 보스 체력바. _fill은 Image Type = Filled (Horizontal)로 설정한다 </summary>
public class UIBossHpBar : MonoBehaviour
{
    private const float FillDuration = 0.15f;

    [SerializeField]
    private GameObject _root;
    [SerializeField]
    private Image _fill;
    [SerializeField]
    private TextMeshProUGUI _txtName;
    [SerializeField]
    private TextMeshProUGUI _txtHp;

    private Tween _fillTween;

    private void Awake()
    {
        _root.SetActive(false);
    }

    private void OnDestroy()
    {
        _fillTween?.Kill();
    }

    public void Show(string bossName, ChangeHpData data)
    {
        _txtName.text = bossName;

        _fillTween?.Kill();
        _fill.fillAmount = data.fillAmount;
        _txtHp.text = FormatHp(data);

        _root.SetActive(true);
    }

    public void SetHp(ChangeHpData data)
    {
        _txtHp.text = FormatHp(data);

        _fillTween?.Kill();
        _fillTween = _fill.DOFillAmount(data.fillAmount, FillDuration).SetLink(gameObject);
    }

    public void Hide()
    {
        _fillTween?.Kill();
        _root.SetActive(false);
    }

    private static string FormatHp(ChangeHpData data)
    {
        return $"{Mathf.CeilToInt(data.remainHp)} / {Mathf.CeilToInt(data.maxHp)}";
    }
}
