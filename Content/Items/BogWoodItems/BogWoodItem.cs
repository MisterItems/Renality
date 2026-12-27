using Renality.Content.Tiles.BogWoodTiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.BogWoodItems
{
    public class BogWoodItem : ModItem
    {

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.value = 0;
            Item.createTile = ModContent.TileType<BogWoodTile>();
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe(1)
                .AddIngredient(ModContent.ItemType<BogWoodWallItem>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
            CreateRecipe(1)
                .AddIngredient(ModContent.ItemType<BogWoodPlatformItem>(), 2)
                .Register();
        }
    }
}
