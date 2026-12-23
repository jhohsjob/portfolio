public class Skill01 : Skill
{
    protected override void Fire(int volleyIndex)
    {
        var projectile = SpawnProjectile(0);
        if (projectile == null)
        {
            return;
        }

        if (projectile.moveBehaviour is HomingMove homing)
        {
            var enemy = _env.GetNearestEnemy(projectile.transform.position, projectile.dir, 10f, 120f);
            homing.Setup(enemy);
        }
        projectile.Shot(_actor);
    }
}
