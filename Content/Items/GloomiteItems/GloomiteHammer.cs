using Renality.Content.Items.BogWoodItems;
using Renality.Content.Items.Materials;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.GloomiteItems
{
    class GloomiteHammer : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 10;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 18;
            Item.useTime = 18;
            Item.width = 36;
            Item.height = 36;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;


            Item.hammer = 70;

            Item.rare = 2;
            Item.value = Item.sellPrice(silver: 10);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 8)
                .AddIngredient(ModContent.ItemType<BogWoodItem>(), 6)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
