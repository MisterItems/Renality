using Renality.Content.Projectiles.Melee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items.GloomiteItems
{
    class GloomiteShortsword : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 33;
            Item.knockBack = 1f;
            Item.useStyle = ItemUseStyleID.Rapier; // Makes the player do the proper arm motion
            Item.useAnimation = 10;
            Item.useTime = 10;
            Item.width = 32;
            Item.height = 32;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.autoReuse = true;
            Item.noUseGraphic = true; // The sword is actually a "projectile", so the item should not be visible when used
            Item.noMelee = true; // The projectile will do the damage and not the item

            Item.rare = 2;
            Item.value = Item.sellPrice(silver: 10);

            Item.shoot = ModContent.ProjectileType<GloomiteShortswordProjectile>();
            Item.shootSpeed = 2f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 7)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}
