#if DEBUG_MODE
using System;
using UnityEngine;


public class UIDebug : MonoBehaviour
{
    private const int WindowId = 9001;
    private const float WindowWidth = 200f;
    private const float ButtonHeight = 44f;

    private UIDebugPresenter _presenter;

    private Rect _windowRect;
    private bool _positioned;
    private bool _consoleOpen;
    private bool _confirmReset;

    public event Action onClickAddUserExp;
    public event Action onClickAddGold;
    public event Action onClickAddGem;
    public event Action onClickUnlockAll;
    public event Action onClickAddShard;
    public event Action onClickResetSave;

    private void Awake()
    {
        _presenter = new UIDebugPresenter(this);
    }

    public void Initialize(UIDebugPresenter.Deps deps)
    {
        _presenter.Initialize(deps);
    }

    private void OnGUI()
    {
        float scale = Mathf.Max(1f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        if (_positioned == false)
        {
            // 처음에는 화면 오른쪽 위에 배치
            _windowRect = new Rect(Screen.width / scale - WindowWidth - 10f, 100f, WindowWidth, 0f);
            _positioned = true;
        }

        _windowRect = GUILayout.Window(WindowId, _windowRect, DrawWindow, "DEBUG", GUILayout.Width(WindowWidth));
    }

    private void DrawWindow(int id)
    {
        if (GUILayout.Button(_consoleOpen ? "Close" : "Open", GUILayout.Height(ButtonHeight)))
        {
            _consoleOpen = !_consoleOpen;
            _confirmReset = false;
            _windowRect.height = 0f;    // 내용에 맞춰 높이를 다시 계산
        }

        if (_consoleOpen)
        {
            if (GUILayout.Button("Add User Exp", GUILayout.Height(ButtonHeight)))
            {
                onClickAddUserExp?.Invoke();
            }

            if (GUILayout.Button("Add Gold", GUILayout.Height(ButtonHeight)))
            {
                onClickAddGold?.Invoke();
            }

            if (GUILayout.Button("Add Gem", GUILayout.Height(ButtonHeight)))
            {
                onClickAddGem?.Invoke();
            }

            if (GUILayout.Button("Unlock All Mercs", GUILayout.Height(ButtonHeight)))
            {
                onClickUnlockAll?.Invoke();
            }

            if (GUILayout.Button("Add Shard x10", GUILayout.Height(ButtonHeight)))
            {
                onClickAddShard?.Invoke();
            }

            // 실수로 지우지 않도록 두 번 눌러야 초기화한다
            if (GUILayout.Button(_confirmReset ? "Confirm Reset?" : "Reset Save", GUILayout.Height(ButtonHeight)))
            {
                if (_confirmReset)
                {
                    onClickResetSave?.Invoke();
                }
                _confirmReset = !_confirmReset;
            }
        }

        GUI.DragWindow();   // 버튼 처리 뒤에 호출해야 버튼 클릭이 막히지 않는다
    }
}
#endif