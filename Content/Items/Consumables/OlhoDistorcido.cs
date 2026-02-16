using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using VelkozMod.Content.NPCs.Bosses; // Namespace atualizado

namespace VelkozMod.Content.Items.Consumables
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
            // Verifica se o boss já existe para não spawnar dois
            return !NPC.AnyNPCs(ModContent.NPCType<OlharDoVazio>());
        }

        public override bool? UseItem(Player player) {
            if (player.whoAmI == Main.myPlayer) {
                SoundEngine.PlaySound(SoundID.Roar, player.position);
                int type = ModContent.NPCType<OlharDoVazio>();
                if (Main.netMode != NetmodeID.MultiplayerClient) {
                    NPC.SpawnOnPlayer(player.whoAmI, type);
                } else {
                    NetMessage.SendData(MessageID.SpawnBossUseLicenseStart, number: player.whoAmI, number2: type);
                }
            }
            return true;
        }

        public override void AddRecipes() {
            CreateRecipe()
                .AddIngredient(ItemID.Lens, 5)
                .AddTile(TileID.DemonAltar)
                .Register();
        }
    }
}