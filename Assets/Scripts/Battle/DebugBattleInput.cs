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
    private const float AutoElementInterval = 0.3f;

    private static readonly ElementType[] _elementTypes =
    {
        ElementType.Water,
        ElementType.Nature,
        ElementType.Fire,
    };

    public static bool debugEnemyPause { get; private set; }
    public static bool debugElementAuto { get; private set; }

    private float _autoTimer;
    private int _autoIndex;

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.pKey.wasPressedThisFrame)
        {
            debugEnemyPause = !debugEnemyPause;
        }

        if (keyboard.oKey.wasPressedThisFrame)
        {
            EventHelper.Send(EventName.DebugStageClear, this);
        }

        UpdateElementInput(keyboard);
    }

    private void UpdateElementInput(Keyboard keyboard)
    {
        bool fill = keyboard.shiftKey.isPressed;

        if (keyboard.digit1Key.wasPressedThisFrame) SendElement(ElementType.Water, fill);
        if (keyboard.digit2Key.wasPressedThisFrame) SendElement(ElementType.Nature, fill);
        if (keyboard.digit3Key.wasPressedThisFrame) SendElement(ElementType.Fire, fill);

        if (keyboard.uKey.wasPressedThisFrame)
        {
            debugElementAuto = !debugElementAuto;
            _autoTimer = 0f;
            Debug.Log($"[Debug] Element auto mode : {debugElementAuto}");
        }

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
    }
}
#endif