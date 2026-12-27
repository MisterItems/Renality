using Renality.Content.Items.BogWoodItems;
using Renality.Content.Tiles.BogWoodTiles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Tiles;
using Renality.Content.Items.Walls;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items
{
    class BogBrickItem : ModItem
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
            Item.createTile = ModContent.TileType<BogBrick>();
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe(4)
                .AddIngredient(ModContent.ItemType<GloomiteOreItem>(), 1)
                .AddIngredient(ItemID.StoneBlock, 2)
                .AddTile(TileID.WorkBenches)
                .Register();
            CreateRecipe(1)
                .AddIngredient(ModContent.ItemType<BogBrickWallItem>(), 4)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}
