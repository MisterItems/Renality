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
    class GloomiteBow : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 13;
            Item.knockBack = 3f;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 15;
            Item.useTime = 15;
            Item.width = 16;
            Item.height = 32;
            Item.UseSound = SoundID.Item5;
            Item.DamageType = DamageClass.Ranged;
            Item.autoReuse = true;

            Item.noMelee = true;

            Item.shoot = ProjectileID.WoodenArrowFriendly;
            Item.shootSpeed = 10f;
            Item.useAmmo = AmmoID.Arrow;

            Item.rare = 2;
            Item.value = Item.sellPrice(silver: 10);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 9)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}