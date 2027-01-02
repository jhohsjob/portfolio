using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class UIBattle : MonoBehaviour
{
    public enum PanelMode { Start, Main, End }

    [SerializeField]
    private UIBattleTop _uitop;
    [SerializeField]
    private RectTransform _topRect;
    [SerializeField]
    private UIBossHpBar _bossHpBar;
    [SerializeField]
    private GameObject _panelStartDirection;
    [SerializeField]
    private GameObject _panelBattleMain;
    [SerializeField]
    private GameObject _panelBattleEnd;

    [SerializeField]
    private TextMeshProUGUI _txtDirection;

    [SerializeField]
    private HpBarController _hpBarController;

    [SerializeField]
    private UIJoystick _uiJoystick;

    [SerializeField]
    private UIDash _uiDash;
    
    [SerializeField]
    private UIElementSkill _uiElementSkill;

    [SerializeField]
    private Button _btnLobby;

    [SerializeField]
    private Button _btnAuto;
    [SerializeField]
    private TextMeshProUGUI _txtAuto;

    public UIBattleTop topView => _uitop;
    public UIBossHpBar bossHpBarView => _bossHpBar;
    public UIJoystick joystickView => _uiJoystick;
    public UIDash dashView => _uiDash;
    public UIElementSkill elementSkillView => _uiElementSkill;
    public HpBarController hpBarController => _hpBarController;

    public event Action onClickLobby;
    public event Action onClickAuto;

    private void Awake()
    {
        _btnLobby.onClick.AddListener(() =>
        {
            onClickLobby?.Invoke();
        });

        if (_btnAuto != null)
        {
            _btnAuto.onClick.AddListener(() => onClickAuto?.Invoke());
        }

        SetAuto(false);
    }

    public void SetAuto(bool isAuto)
    {
        if (_txtAuto != null)
        {
            _txtAuto.text = isAuto ? "AUTO ON" : "AUTO OFF";
        }
    }

    public async UniTaskVoid StartDirectionAsync()
    {
        _txtDirection.text = "START";

        bool canceled = await UniTask.Delay(1000, cancellationToken: destroyCancellationToken).SuppressCancellationThrow();
        if (canceled)
        {
            return;
        }

        PanelChange(PanelMode.Main);
    }

    public void BattleWinDirection()
    {
        _txtDirection.text = "YOU Win";

        PanelChange(PanelMode.End);
    }

    public void BattleLoseDirection()
    {
        _txtDirection.text = "YOU DIE";

        PanelChange(PanelMode.End);
    }

    public void PanelChange(PanelMode mode)
    {
        switch (mode)
        {
            case PanelMode.Start:
                _panelStartDirection.SetActive(true);
                _panelBattleMain.SetActive(false);
                _panelBattleEnd.SetActive(false);
                break;

            case PanelMode.Main:
                _panelStartDirection.SetActive(false);
                _panelBattleMain.SetActive(true);
                _panelBattleEnd.SetActive(false);
                break;

            case PanelMode.End:
                _panelStartDirection.SetActive(true);
                _panelBattleMain.SetActive(false);
                _panelBattleEnd.SetActive(true);
                break;
        }
    }

    public float GetTopUIHeight()
    {
        float screenHeight = Screen.height;
        float camHeight = Camera.main.orthographicSize * 2f;

        float uiRatio = _topRect.rect.height / screenHeight;

        return camHeight * uiRatio;
    }
}