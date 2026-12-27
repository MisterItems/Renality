using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Tiles.BogWoodTiles;

namespace Renality.Content.Items.BogWoodItems
{
    public class BogWoodPlatformItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.autoReuse = true;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;
            Item.width = 8;
            Item.height = 10;
            Item.DefaultToPlaceableTile(ModContent.TileType<BogWoodPlatform>());
            // Item.value = 150;
        }

        public override void AddRecipes()
        {
            CreateRecipe(2)
                .AddIngredient(ModContent.ItemType<BogWoodItem>(), 1)
                .Register();
        }
    }
}
