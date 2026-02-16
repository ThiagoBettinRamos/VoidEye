using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using VoidGaze.Content.Projectiles;

namespace VoidGaze.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class OlharDoVazio : ModNPC
    {
        public int AI_State { get => (int)NPC.ai[0]; set => NPC.ai[0] = value; }
        public int AI_Timer { get => (int)NPC.ai[1]; set => NPC.ai[1] = value; }

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 1;
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults() {
            NPC.width = 160; // Maior como pedido
            NPC.height = 160;
            NPC.damage = 100;
            NPC.defense = 50;
            NPC.lifeMax = 60000;
            NPC.boss = true;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.aiStyle = -1;
            Music = MusicID.Boss2;
        }

        public override void AI() {
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (!player.active || player.dead) {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            // Movimentação flutuante agressiva
            Vector2 targetPos = player.Center + new Vector2(0, -350);
            Vector2 move = targetPos - NPC.Center;
            NPC.velocity = (NPC.velocity * 20f + move.SafeNormalize(Vector2.Zero) * 9f) / 21f;

            AI_Timer++;

            // Maquina de estados de ataque (O que faltava!)
            switch (AI_State) {
                case 0: // Q - Fissão
                    if (AI_Timer % 100 == 0) AtacarQ(player);
                    if (AI_Timer > 300) SwitchState(1);
                    break;
                case 1: // W - Fenda
                    if (AI_Timer % 120 == 0) AtacarW(player);
                    if (AI_Timer > 360) SwitchState(0);
                    break;
            }
        }

        private void SwitchState(int newState) {
            AI_State = newState;
            AI_Timer = 0;
            NPC.netUpdate = true;
        }

        private void AtacarQ(Player player) {
            if (Main.netMode != NetmodeID.MultiplayerClient) {
                Vector2 vel = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 12f;
                Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel, ModContent.ProjectileType<PlasmaBolt>(), 45, 1f, Main.myPlayer);
            }
        }

        private void AtacarW(Player player) {
            if (Main.netMode != NetmodeID.MultiplayerClient) {
                Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ModContent.ProjectileType<VoidRift>(), 60, 0f, Main.myPlayer);
            }
        }
    }
}