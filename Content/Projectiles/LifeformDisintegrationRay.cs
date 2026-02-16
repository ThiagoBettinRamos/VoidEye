using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace VelKozMod.Content.Projectiles
{
    public class LifeformDisintegrationRay : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 12;
            Projectile.height = 12;
            Projectile.hostile = true;
            Projectile.timeLeft = 60;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.rotation = Projectile.velocity.ToRotation();
        }
    }
}
