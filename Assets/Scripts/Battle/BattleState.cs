using UnityEngine;


public interface IBattleState
{
    bool IsRunning();
    void SetStatus(BattleStatus status);
}

public class BattleState : IBattleState
{
    private BattleStatus _status = BattleStatus.None;

    public void SetStatus(BattleStatus status)
    {
        _status = status;

        switch (_status)
        {
            case BattleStatus.Running:
#if DEBUG_MODE
                Time.timeScale = DebugBattleInput.debugTimeScale;
#else
                Time.timeScale = 1f;
#endif
                break;
            case BattleStatus.Paused:
                Time.timeScale = 0f;
                break;
        }

        EventHelper.Send(EventName.BattleStatus, this, _status);
    }

    public bool IsRunning()
    {
        return _status == BattleStatus.Running;
    }
}