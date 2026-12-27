using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Tiles.BogWoodTiles;

namespace Renality.Content.Items.BogWoodItems
{
    public class BogWoodChairItem : ModItem
    {
        public override void SetStaticDefaults() { }

        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 32;
            Item.maxStack = 9999;
            Item.useTurn = true;
            Item.autoReuse = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.consumable = true;
            Item.createTile = ModContent.TileType<BogWoodChair>();
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<BogWoodItem>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
