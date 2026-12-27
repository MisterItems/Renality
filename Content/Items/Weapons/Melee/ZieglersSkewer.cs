using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Audio;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;
using Microsoft.Xna.Framework;
using Renality.Content.Projectiles.Melee;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items.Weapons.Melee
{
    class ZieglersSkewer : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 22;
            Item.knockBack = 4f;
            Item.useStyle = ItemUseStyleID.Rapier; // Makes the player do the proper arm motion
            Item.useAnimation = 20;
            Item.useTime = 20;
            Item.width = 52;
            Item.height = 52;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.autoReuse = false;
            Item.noUseGraphic = true; // The sword is actually a "projectile", so the item should not be visible when used
            Item.noMelee = true; // The projectile will do the damage and not the item

            Item.rare = 2;
            Item.value = Item.sellPrice(silver : 50);

            Item.shoot = ModContent.ProjectileType<ZieglersSkewerProjectile>(); // The projectile is what makes a shortsword work
            Item.shootSpeed = 2.1f; // This value bleeds into the behavior of the projectile as velocity, keep that in mind when tweaking values
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item72 with { Pitch = 0.5f, Volume = 1.5f }, position);

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 14)
                .AddIngredient(ItemID.Diamond, 1)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}


