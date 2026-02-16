using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace VoidGaze.Content.Projectiles
{
    public class VoidHomingEnergy : ModProjectile
    {
        public override void SetDefaults() {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.timeLeft = 300;
            Projectile.extraUpdates = 1;
        }

        public override void AI() {
            Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, DustID.PurpleCrystalShard);
            
            // Lógica de busca (Homing)
            NPC target = null;
            float maxDist = 800f;
            for (int i = 0; i < Main.maxNPCs; i++) {
                NPC npc = Main.npc[i];
                if (npc.CanBeChasedBy()) {
                    float dist = Vector2.Distance(npc.Center, Projectile.Center);
                    if (dist < maxDist) {
                        maxDist = dist;
                        target = npc;
                    }
                }
            }

            if (target != null) {
                Vector2 desiredVelocity = (target.Center - Projectile.Center).SafeNormalize(Vector2.Zero) * 15f;
                Projectile.velocity = Vector2.Lerp(Projectile.velocity, desiredVelocity, 0.1f);
            }
        }
    }
}