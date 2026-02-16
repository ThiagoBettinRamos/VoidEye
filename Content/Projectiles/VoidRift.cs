using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace VelKozMod.Content.Projectiles
{
    public class VoidRift : ModProjectile
    {
        public override void SetDefaults()
        {
            Projectile.width = 80;
            Projectile.height = 80;
            Projectile.hostile = true;
            Projectile.timeLeft = 180;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            Projectile.rotation += 0.03f;
        }
    }
}
