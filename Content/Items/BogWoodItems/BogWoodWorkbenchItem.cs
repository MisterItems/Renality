using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Tiles.BogWoodTiles;

namespace Renality.Content.Items.BogWoodItems
{
    public class BogWoodWorkbenchItem : ModItem
    {
        public override void SetStaticDefaults() { }

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 14;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<BogWoodWorkbench>();
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<BogWoodItem>(), 10)
                .Register();
        }
    }
}
