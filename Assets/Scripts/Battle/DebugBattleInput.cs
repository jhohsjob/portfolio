#if DEBUG_MODE
using UnityEngine;
using UnityEngine.InputSystem;


public readonly struct DebugElementRequest
{
    public readonly ElementType type;
    public readonly bool fillLevel;     // true면 다음 레벨까지 채움

    public DebugElementRequest(ElementType type, bool fillLevel)
    {
        this.type = type;
        this.fillLevel = fillLevel;
    }
}

public class DebugBattleInput : MonoBehaviour
{
    private const int WindowId = 9002;     // UIDebug 창(9001)과 달라야 한다
    private const float AutoElementInterval = 0.3f;
    private const float PanelWidth = 220f;
    private const float ButtonHeight = 44f;

    private static readonly ElementType[] _elementTypes =
    {
        ElementType.Water,
        ElementType.Nature,
        ElementType.Fire,
    };

    public static bool debugEnemyPause { get; private set; }
    public static bool debugElementAuto { get; private set; }
    public static bool debugInvincible { get; private set; }
    public static float debugTimeScale { get; private set; } = 1f;

    private Rect _windowRect;
    private bool _positioned;
    private bool _visible;
    private float _autoTimer;
    private int _autoIndex;

    private void Update()
    {
        UpdateKeyboardInput();
        UpdateElementAuto();    // 키보드가 없는 기기에서도 동작해야 한다
    }

    private void UpdateKeyboardInput()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.iKey.wasPressedThisFrame) ToggleInvincible();
        if (keyboard.pKey.wasPressedThisFrame) ToggleEnemyPause();
        if (keyboard.oKey.wasPressedThisFrame) ClearStage();
        if (keyboard.uKey.wasPressedThisFrame) ToggleElementAuto();

        bool fill = keyboard.shiftKey.isPressed;

        if (keyboard.digit1Key.wasPressedThisFrame) SendElement(ElementType.Water, fill);
        if (keyboard.digit2Key.wasPressedThisFrame) SendElement(ElementType.Nature, fill);
        if (keyboard.digit3Key.wasPressedThisFrame) SendElement(ElementType.Fire, fill);
    }

    private void OnGUI()
    {
        float scale = Mathf.Max(1f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        if (_positioned == false)
        {
            // 처음에는 화면 왼쪽에 배치
            _windowRect = new Rect(10f, Screen.height / scale * 0.25f, PanelWidth, 0f);
            _positioned = true;
        }

        _windowRect = GUILayout.Window(WindowId, _windowRect, DrawWindow, "BATTLE", GUILayout.Width(PanelWidth));
    }

    private void DrawWindow(int id)
    {
        if (Button(_visible ? "Close" : "Open"))
        {
            _visible = !_visible;
            _windowRect.height = 0f;    // 내용에 맞춰 높이를 다시 계산
        }

        if (_visible)
        {
            DrawButtons();
        }

        GUI.DragWindow();   // 버튼 처리 뒤에 호출해야 버튼 클릭이 막히지 않는다
    }

    private void DrawButtons()
    {
        if (Button($"Invincible : {OnOff(debugInvincible)}")) ToggleInvincible();
        if (Button($"Enemy Pause : {OnOff(debugEnemyPause)}")) ToggleEnemyPause();
        if (Button($"Element Auto : {OnOff(debugElementAuto)}")) ToggleElementAuto();

        foreach (var type in _elementTypes)
        {
            GUILayout.BeginHorizontal();
            if (Button($"{type} +1")) SendElement(type, false);
            if (Button("Fill", GUILayout.Width(60))) SendElement(type, true);
            GUILayout.EndHorizontal();
        }

        if (Button("Kill All")) EventHelper.Send(EventName.DebugKillAll, this);
        if (Button("Spawn Boss")) EventHelper.Send(EventName.DebugSpawnBoss, this);
        if (Button("Boss HP 49%")) EventHelper.Send(EventName.DebugBossHalfHp, this);
        if (Button("Next Map Level")) EventHelper.Send(EventName.DebugNextMapLevel, this);
        if (Button($"Time Scale : x{debugTimeScale}")) CycleTimeScale();
        if (Button($"Info : {OnOff(DebugBattleInfo.visible)}")) DebugBattleInfo.visible = !DebugBattleInfo.visible;
        if (Button("Stage Clear")) ClearStage();
    }

    private static bool Button(string label, params GUILayoutOption[] options)
    {
        if (options.Length == 0)
        {
            return GUILayout.Button(label, GUILayout.Height(ButtonHeight));
        }

        return GUILayout.Button(label, options[0], GUILayout.Height(ButtonHeight));
    }

    private static string OnOff(bool value) => value ? "ON" : "OFF";

    private void ToggleInvincible() => debugInvincible = !debugInvincible;

    private void ToggleEnemyPause() => debugEnemyPause = !debugEnemyPause;

    private void ToggleElementAuto()
    {
        debugElementAuto = !debugElementAuto;
        _autoTimer = 0f;
    }

    // x1 -> x3 -> x0.5 -> x1
    private void CycleTimeScale()
    {
        debugTimeScale = debugTimeScale == 1f ? 3f : debugTimeScale == 3f ? 0.5f : 1f;

        // 일시정지 중에는 값만 바꾸고, 재개할 때 BattleState가 적용한다
        if (Time.timeScale > 0f)
        {
            Time.timeScale = debugTimeScale;
        }
    }

    private void ClearStage()
    {
        EventHelper.Send(EventName.DebugStageClear, this);
    }

    private void UpdateElementAuto()
    {
        if (debugElementAuto == false)
        {
            return;
        }

        // 일시정지(timeScale 0) 중에는 멈춘다
        _autoTimer += Time.deltaTime;
        if (_autoTimer >= AutoElementInterval)
        {
            _autoTimer -= AutoElementInterval;

            SendElement(_elementTypes[_autoIndex], false);
            _autoIndex = (_autoIndex + 1) % _elementTypes.Length;
        }
    }

    private void SendElement(ElementType type, bool fillLevel)
    {
        EventHelper.Send(EventName.DebugAddElement, this, new DebugElementRequest(type, fillLevel));
    }

    private void OnDestroy()
    {
        // static이라 전투 종료 후에도 남지 않도록 초기화
        debugElementAuto = false;
        debugEnemyPause = false;
        debugInvincible = false;
        debugTimeScale = 1f;
        Time.timeScale = 1f;
    }
}
#endif