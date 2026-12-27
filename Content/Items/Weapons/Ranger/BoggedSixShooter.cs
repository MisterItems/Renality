using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items.Weapons.Ranger
{
    public class BoggedSixShooter : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.scale = 0.8f;
            Item.width = 44;
            Item.height = 20;
            Item.damage = 15;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 4; // Time between bullets
            Item.useAnimation = 24; // 6 bullets in burst
            Item.reuseDelay = 40; // Delay before next burst
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 3f;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = 2;
            Item.autoReuse = true;

            Item.shoot = ProjectileID.Bullet;
            Item.shootSpeed = 12f;
            Item.useAmmo = AmmoID.Bullet;

            // Remove UseSound so we can manually play it per shot
            Item.UseSound = null;
        }

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Play Boomstick sound each time a bullet is fired
            SoundEngine.PlaySound(SoundID.Item41, player.Center);

            // Random spread for each bullet
            float spread = MathHelper.ToRadians(5f);
            velocity = velocity.RotatedBy(Main.rand.NextFloat(-spread, spread));

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);

            return false; // Prevent default automatic projectile
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 6)
                .AddIngredient(ItemID.Musket, 1)
                .AddTile(TileID.WorkBenches)
                .Register();
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 6)
                .AddIngredient(ItemID.TheUndertaker, 1)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}