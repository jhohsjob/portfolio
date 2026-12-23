using UnityEngine;


/// <summary>
/// 한 번에 multiShotCount발을 spreadAngle 간격으로 발사한다.
/// Forward/Target: 조준 방향을 중심으로 부채꼴
/// Fixed: angleOffset 방향부터 spreadAngle씩 (십자: 90도 4발, 엑스: 오프셋 45도 + 90도 4발)
/// </summary>
public class MultiShotSkill : Skill
{
    protected override void Fire(int volleyIndex)
    {
        Vector3 baseDirection = GetAimDirection();
        bool isFixed = _data.aimMode == SkillAimMode.Fixed;
        float startAngle = isFixed ? 0f : -_spreadAngle * (_multiShotCount - 1) * 0.5f;

        for (int j = 0; j < _multiShotCount; j++)
        {
            var projectile = SpawnProjectile(0);
            if (projectile == null)
            {
                continue;
            }

            float angle = startAngle + _spreadAngle * j;
            Vector3 dir = Quaternion.Euler(0f, 0f, angle) * baseDirection;

            if (projectile.moveBehaviour is HomingMove homing)
            {
                var enemy = _env.GetNearestEnemy(projectile.transform.position, projectile.dir, 10f, 120f);
                homing.Setup(enemy);
            }
            projectile.Shot(_actor, dir);
        }
    }
}
