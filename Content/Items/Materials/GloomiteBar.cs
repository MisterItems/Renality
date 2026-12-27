using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Tiles;

namespace Renality.Content.Items.Materials
{
    public class GloomiteBar : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 15;
            Item.height = 12;
            Item.createTile = ModContent.TileType<GloomiteBars>();
            Item.maxStack = 9999;
            Item.value = Item.sellPrice(silver: 80);
            Item.rare = 2;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTurn = true;
            Item.useAnimation = 15;
            Item.useTime = 10;
            Item.autoReuse = true;
            Item.consumable = true;
        }
        public override void AddRecipes()
        {
            CreateRecipe().
                AddIngredient<GloomiteOreItem>(4).
                AddTile(TileID.Furnaces).
                Register();
        }
    }
}
