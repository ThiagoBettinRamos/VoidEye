using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using VoidGaze.Content.Projectiles;

namespace VoidGaze.Content.Items
{
    public class VoidBlade : ModItem
    {
        public override void SetDefaults() {
            Item.damage = 250; 
            Item.DamageType = DamageClass.Melee;
            Item.width = 120; // Visualmente gigante
            Item.height = 120;
            Item.useTime = 12;
            Item.useAnimation = 12;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.knockBack = 8;
            Item.value = Item.buyPrice(platinum: 1);
            Item.rare = ItemRarityID.Purple;
            Item.UseSound = SoundID.Item71;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<VoidHomingEnergy>(); // Projétil teleguiado custom
            Item.shootSpeed = 15f;
        }

        public override void AddRecipes() {
            CreateRecipe().AddIngredient(ItemID.FragmentNebula, 20).AddTile(TileID.LunarCraftingStation).Register();
        }
    }
}