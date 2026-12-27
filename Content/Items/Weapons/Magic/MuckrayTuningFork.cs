using Microsoft.Xna.Framework;
using Renality.Content.Items.Materials;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Projectiles.Magic;

namespace Renality.Content.Items.Weapons.Magic
{
    public class MuckrayTuningFork : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 72;
            Item.height = 72;

            Item.DamageType = DamageClass.Magic;
            Item.damage = 40;
            Item.mana = 18;
            Item.knockBack = 0f;

            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useTime = 25; // 0.8s at 60 ticks/sec
            Item.useAnimation = 25;
            Item.autoReuse = true; // holding the button fires it every 0.8s automatically
            Item.noMelee = true;

            Item.shoot = ModContent.ProjectileType<MuckrayTuningForkBeam>();
            Item.shootSpeed = 16f; // only used as an aim-direction vector here, the beam doesn't actually travel

            Item.value = Item.buyPrice(gold: 3);
            Item.rare = ItemRarityID.LightRed;
            Item.UseSound = SoundID.Item12;
        }

        public override void SetStaticDefaults()
        {
            Item.staff[Type] = true;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 12)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 5)
                .AddTile(TileID.Solidifier)
                .Register();
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            // Offset the spawn point a little way out from the player's center, in the
            // direction being fired, so the beam reads as coming from the fork itself
            // rather than from directly on top of the player.
            Vector2 aimDir = velocity.SafeNormalize(Vector2.UnitX);
            Vector2 spawnPos = player.Center + aimDir * 10f;
            Projectile.NewProjectile(source, spawnPos, velocity, type, damage, knockback, player.whoAmI);

            return false; // we've already spawned it manually above
        }
    }
}