using Microsoft.Xna.Framework;
using Renality.Content.Items.Materials;
using Renality.Content.Projectiles.Ranger;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.Weapons.Ranger
{
    class MechOozeBlaster : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 70;
            Item.height = 28;
            Item.maxStack = 1;
            Item.rare = 3;
            Item.value = Item.sellPrice(gold: 1);
            Item.DamageType = DamageClass.Ranged;
            Item.damage = 17;
            Item.knockBack = 2.5f;
            Item.useTime = 2; // Time between bullets
            Item.useAnimation = 14; // burst time
            Item.reuseDelay = 20; // Delay before next burst
            Item.useStyle = 5;
            Item.noMelee = true;
            //Item.UseSound = SoundID.Item72;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<MechOozeBlasterProjectile>();
            Item.shootSpeed = 20f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 14)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 7)
                .AddTile(TileID.Solidifier)
                .Register();
        }

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Play Boomstick sound each time a bullet is fired
            SoundEngine.PlaySound(SoundID.Item72, player.Center);

            // Random spread for each bullet
            float spread = MathHelper.ToRadians(7.5f);
            velocity = velocity.RotatedBy(Main.rand.NextFloat(-spread, spread));

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);

            return false; // Prevent default automatic projectile
        }
    }
}