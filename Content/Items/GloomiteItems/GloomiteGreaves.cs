using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.Localization;
using Terraria;
using Terraria.ModLoader;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items.GloomiteItems
{
    [AutoloadEquip(EquipType.Legs)]
    class GloomiteGreaves : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 22; // Width of the item
            Item.height = 18; // Height of the item
            Item.value = Item.sellPrice(silver: 50); // How many coins the item is worth
            Item.rare = 2; // The rarity of the item
            Item.defense = 7; // The amount of defense the item will give when equipped
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 15)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}