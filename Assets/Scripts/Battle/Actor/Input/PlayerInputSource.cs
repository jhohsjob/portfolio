using UnityEngine;


public class PlayerInputSource : IInputSource
{
    private Vector2 _manualDirection;
    private Vector2 _autoDirection;

    public bool isAuto { get; private set; }
    public bool hasManualInput => _manualDirection != Vector2.zero;

    // 수동 입력이 있으면 항상 우선한다
    public Vector2 MoveDirection => _manualDirection != Vector2.zero || isAuto == false ? _manualDirection : _autoDirection;

    private Vector2 _lookDirection = Vector2.right;
    public Vector2 LookDirection => _lookDirection;

    public void UpdateInput()
    {
        // polling 방식이면 여기서 입력 읽기
    }

    public void SetMoveDirection(Vector2 input)
    {
        _manualDirection = input;
        RefreshLookDirection();
    }

    public void SetAuto(bool auto)
    {
        isAuto = auto;
        _autoDirection = Vector2.zero;
    }

    public void SetAutoMoveDirection(Vector2 input)
    {
        _autoDirection = input;
        RefreshLookDirection();
    }

    // LookDirection은 대시 방향으로 쓰이므로 이동 방향을 따른다
    private void RefreshLookDirection()
    {
        if (MoveDirection != Vector2.zero)
        {
            _lookDirection = MoveDirection.normalized;
        }
    }

    public void OnMove(Vector2 value)
    {
        SetMoveDirection(value);
    }
}