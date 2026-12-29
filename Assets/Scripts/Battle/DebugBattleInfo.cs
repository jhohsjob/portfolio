#if DEBUG_MODE
using UnityEngine;


public class DebugBattleInfo : MonoBehaviour
{
    private const float Width = 180f;
    private const float Height = 110f;

    public static bool visible { get; set; }

    private ActorWorld _world;
    private Player _player;
    private float _deltaTime;

    public void Init(ActorWorld world, Player player)
    {
        _world = world;
        _player = player;
    }

    private void Update()
    {
        // 배속, 일시정지와 무관한 실제 프레임 시간을 부드럽게 만든다
        _deltaTime = Mathf.Lerp(_deltaTime, Time.unscaledDeltaTime, 0.1f);
    }

    private void OnGUI()
    {
        if (visible == false || _world == null || _player == null || _player.stat == null)
        {
            return;
        }

        float scale = Mathf.Max(1f, Screen.height / 1080f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

        float fps = _deltaTime > 0f ? 1f / _deltaTime : 0f;
        string text = $"FPS : {fps:0}\n" +
                      $"Enemies : {_world.debugEnemyCount}\n" +
                      $"Phase : {_world.debugPhase}\n" +
                      $"Attack : {_player.stat.offensive.attack:0.#}\n" +
                      $"Move Speed : {_player.moveSpeed:0.##}";

        // 화면 오른쪽에 표시
        GUI.Box(new Rect(Screen.width / scale - Width - 10f, Screen.height / scale * 0.25f, Width, Height), text);
    }
}
#endif
