public class Skill03 : Skill
{
    protected override void Fire(int volleyIndex)
    {
        var projectile = SpawnProjectile(0);
        if (projectile == null)
        {
            return;
        }

        projectile.Shot(_actor);
        projectile.onDied += HandleDied;
    }

    private void HandleDied(ActorBase actor)
    {
        var projectile = SpawnProjectile(1, actor.transform.position);
        projectile?.Shot(_actor);
    }
}
