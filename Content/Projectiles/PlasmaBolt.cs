using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace VelKozMod.Content.Projectiles
{
    public class PlasmaBolt : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 20;
            Projectile.height = 20;
            Projectile.hostile = true;
            Projectile.penetrate = -1;
            Projectile.timeLeft = 180;
        }

        public override void AI() {
            Projectile.rotation += 0.2f;
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleCrystalShard);
            
            // Lógica de Fissão: se o tempo de vida chega a 50%, divide
            if (Projectile.timeLeft == 90) {
                Split();
                Projectile.Kill();
            }
        }

        private void Split() {
            if (Main.netMode != NetmodeID.MultiplayerClient) {
                Vector2 vel1 = Projectile.velocity.RotatedBy(MathHelper.PiOver2);
                Vector2 vel2 = Projectile.velocity.RotatedBy(-MathHelper.PiOver2);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel1, Type, Projectile.damage, Projectile.knockBack, Main.myPlayer, 1);
                Projectile.NewProjectile(Projectile.GetSource_FromThis(), Projectile.Center, vel2, Type, Projectile.damage, Projectile.knockBack, Main.myPlayer, 1);
            }
        }
    }
}