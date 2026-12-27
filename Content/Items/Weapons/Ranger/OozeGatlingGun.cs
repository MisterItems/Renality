using Microsoft.Xna.Framework;
using Terraria.Audio;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Renality.Content.Projectiles.Ranger;

namespace Renality.Content.Items.Weapons.Ranger
{
    class OozeGatlingGun : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.scale = 1f;
            Item.width = 52;
            Item.height = 30;

            Item.damage = 35;
            Item.DamageType = DamageClass.Ranged;
            Item.useTime = 4;
            Item.useAnimation = 4;
            Item.reuseDelay = 4;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 9f;
            Item.rare = 3;
            Item.autoReuse = true;

            Item.shoot = ModContent.ProjectileType<OozeGatlingGunProjectile>();
            Item.shootSpeed = 12f;
            Item.UseSound = SoundID.Item61;

            Item.value = Item.sellPrice(gold: 2);
        }

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float spread = MathHelper.ToRadians(2.5f);
            velocity = velocity.RotatedBy(Main.rand.NextFloat(-spread, spread));

            // Gun barrel offset — tweak this until it matches your sprite
            Vector2 muzzleOffset = Vector2.Normalize(velocity) * 30f; // 30 pixels forward from player
            position += muzzleOffset;
            position.Y += 3f;

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI);
            return false; // We spawn manually
        }


        // Adjust where the weapon is drawn when held
        public override Vector2? HoldoutOffset()
        {
            // X shifts left/right, Y shifts up/down
            // These values center a 52x30 gun sprite on the player
            return new Vector2(-16f, 5f);
        }
    }
}