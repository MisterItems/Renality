using Renality.Content.Items.Materials;
using Renality.Content.Projectiles.Melee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.GloomiteItems
{
    class GloomiteBroadsword : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 23;
            Item.knockBack = 6f;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.useAnimation = 13;
            Item.useTime = 13;
            Item.width = 42;
            Item.height = 42;
            Item.scale = 1.2f;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = DamageClass.Melee;
            Item.autoReuse = true;

            Item.rare = 2;
            Item.value = Item.sellPrice(silver: 10);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}