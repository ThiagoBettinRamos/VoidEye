using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using VelKozMod.Content.Projectiles;

namespace VelKozMod.Content.NPCs.Bosses
{
    [AutoloadBossHead]
    public class OlharDoVazio : ModNPC
    {
        // Máquina de Estados para os ataques (AI_Timer e AI_State)
        public int AI_State {
            get => (int)NPC.ai[0];
            set => NPC.ai[0] = value;
        }
        public int AI_Timer {
            get => (int)NPC.ai[1];
            set => NPC.ai[1] = value;
        }

        private int phase = 1;

        public override void SetStaticDefaults() {
            Main.npcFrameCount[Type] = 1; // Ajustar se houver animação
            NPCID.Sets.MPAllowedEnemies[Type] = true;
            NPCID.Sets.BossBestiaryPriority.Add(Type);
        }

        public override void SetDefaults() {
            NPC.width = 100;
            NPC.height = 100;
            NPC.damage = 80;
            NPC.defense = 45;
            NPC.lifeMax = 45000;
            NPC.HitSound = SoundID.NPCHit1;
            NPC.DeathSound = SoundID.NPCDeath1;
            NPC.knockBackResist = 0f;
            NPC.noGravity = true;
            NPC.noTileCollide = true;
            NPC.value = Item.buyPrice(gold: 15);
            NPC.SpawnWithHigherTime(30);
            NPC.boss = true;
            NPC.npcSlots = 10f;
            
            // Música sugerida: Boss 2 ou uma trilha customizada do Vazio
            Music = MusicID.Boss2; 

            // Configuração para Expert/Master Mode
            if (Main.expertMode) {
                NPC.lifeMax = 60000;
                NPC.damage = 120;
            }
        }

        public override void AI() {
            // Se não houver jogador, foge
            NPC.TargetClosest(true);
            Player player = Main.player[NPC.target];
            if (NPC.target < 0 || NPC.target == 255 || player.dead || !player.active) {
                NPC.velocity.Y -= 0.5f;
                NPC.EncourageDespawn(10);
                return;
            }

            // Transição de Fases
            CheckPhases();

            // Lógica de Movimentação Suave (Hovering)
            Vector2 targetPos = player.Center + new Vector2(0, -300);
            Vector2 move = targetPos - NPC.Center;
            float speed = phase == 3 ? 12f : 8f;
            NPC.velocity = (NPC.velocity * 15f + move.SafeNormalize(Vector2.Zero) * speed) / 16f;

            // Seleção de Ataques (AI State Machine)
            AI_Timer++;
            switch (AI_State) {
                case 0: FissãoPlasmatica(player); break;
                case 1: FendaDimensional(player); break;
                case 2: DesintegracaoTotal(player); break;
            }
        }

        private void CheckPhases() {
            if (NPC.life < NPC.lifeMax * 0.2f) phase = 3;
            else if (NPC.life < NPC.lifeMax * 0.6f) phase = 2;
        }

        // Inspirado no Q do Vel'Koz
        private void FissãoPlasmatica(Player player) {
            if (AI_Timer % 90 == 0) {
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    Vector2 vel = (player.Center - NPC.Center).SafeNormalize(Vector2.Zero) * 10f;
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vel, ModContent.ProjectileType<PlasmaBolt>(), 40, 1f, Main.myPlayer);
                }
            }
            if (AI_Timer > 300) { AI_Timer = 0; AI_State = 1; NPC.netUpdate = true; }
        }

        // Inspirado no W/E do Vel'Koz
        private void FendaDimensional(Player player) {
            if (AI_Timer % 120 == 0) {
                SoundEngine.PlaySound(SoundID.Item103, player.Center);
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    // Spawna uma fenda circular onde o player está
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center, Vector2.Zero, ModContent.ProjectileType<VoidRift>(), 50, 0f, Main.myPlayer);
                }
            }
            if (AI_Timer > 360) { AI_Timer = 0; AI_State = phase >= 3 ? 2 : 0; NPC.netUpdate = true; }
        }

        // Inspirado na Ultimate (R) - Apenas Fase 3
        private void DesintegracaoTotal(Player player) {
            NPC.velocity *= 0.9f; // Fica quase parado ao canalizar
            if (AI_Timer % 2 == 0) {
                float rotation = (player.Center - NPC.Center).ToRotation();
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, rotation.ToRotationVector2() * 5f, ModContent.ProjectileType<LifeformDisintegrationRay>(), 100, 0f, Main.myPlayer);
                }
            }
            if (AI_Timer > 200) { AI_Timer = 0; AI_State = 0; NPC.netUpdate = true; }
        }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {
            // Regra de drop: Treasure Bag no Expert, itens direto no Classic
            npcLoot.Add(ItemDropRule.BossBag(ItemID.KingSlimeBossBag)); // Substitua por sua Bag
            npcLoot.Add(ItemDropRule.Common(ItemID.GoldBar, 1, 15, 20)); // Exemplo
        }
    }
}