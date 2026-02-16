using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using VoidGaze.Content.NPCs.Bosses;

namespace VoidGaze.Content.Items.Consumables
{
    public class OlhoDistorcido : ModItem
    {
        public override void SetStaticDefaults() {
            ItemID.Sets.SortingPriorityBossSpawns[Type] = 12;
        }

        public override void SetDefaults() {
            Item.width = 24;
            Item.height = 24;
            Item.maxStack = 20;
            Item.value = Item.sellPrice(0, 1, 0, 0);
            Item.rare = ItemRarityID.Purple;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.useStyle = ItemUseStyleID.HoldUp;
            Item.consumable = true;
        }

        public override bool CanUseItem(Player player) {
            // Verifica se o boss já existe
            return !NPC.AnyNPCs(ModContent.NPCType<OlharDoVazio>());
        }

        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) {
                // Som de rugido
                SoundEngine.PlaySound(SoundID.Roar, player.position);

                int type = ModContent.NPCType<OlharDoVazio>();

                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    // Singleplayer: Spawn direto
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                }
                else {
                    // MULTIPLAYER: A forma mais limpa e moderna. 
                    // Se o MessageID está dando erro, enviamos o pacote via ID numérico bruto (51)
                    // que é o código interno do Terraria para "Spawnar Boss"
                    NetMessage.SendData(51, -1, -1, null, player.whoAmI, type);
                }
            }
            return true;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient(ItemID.Lens, 5)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}