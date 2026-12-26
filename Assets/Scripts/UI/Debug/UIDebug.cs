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

    public event Action onClickAddUserExp;
    public event Action onClickAddGold;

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
        }

        GUI.DragWindow();   // 버튼 처리 뒤에 호출해야 버튼 클릭이 막히지 않는다
    }
}
#endif