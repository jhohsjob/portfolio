using UnityEngine;


public static class PhysicsLayers
{
    public const string Player = "Player";
    public const string Enemy = "Enemy";
    public const string Projectile = "Projectile";
    public const string Item = "Item";

    // Player-Projectile은 몬스터 투사체가 있으므로 무시하지 않는다 (아군 판정은 ActorProjectile의 team 비교)
    // 서로 충돌(트리거 판정)할 필요가 없는 쌍
    private static readonly string[][] _ignorePairs =
    {
        new[] { Enemy, Enemy },
        new[] { Enemy, Item },
        new[] { Projectile, Projectile },
        new[] { Projectile, Item },
        new[] { Item, Item },
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void SetupCollisionMatrix()
    {
        foreach (var pair in _ignorePairs)
        {
            int a = LayerMask.NameToLayer(pair[0]);
            int b = LayerMask.NameToLayer(pair[1]);

            if (a < 0 || b < 0)
            {
                Debug.LogWarning($"[PhysicsLayers] 레이어가 없습니다: {pair[0]}, {pair[1]} (Tags and Layers 확인)");
                continue;
            }

            Physics2D.IgnoreLayerCollision(a, b, true);
        }
    }
}
