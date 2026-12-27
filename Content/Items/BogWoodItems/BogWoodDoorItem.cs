using Terraria.ModLoader;
using Terraria;
using Terraria.ID;
using Renality.Content.Tiles.BogWoodTiles;

namespace Renality.Content.Items.BogWoodItems
{
    public class BogWoodDoorItem : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<BogWoodDoorClosed>());
            Item.width = 14;
            Item.height = 28;
            Item.value = 150;
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<BogWoodItem>(6)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}