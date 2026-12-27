using Microsoft.Xna.Framework;
using Renality.Content.Dusts;
using Renality.Content.Items.Materials;
using Renality.Content.Projectiles.Magic;
using Renality.Content.Projectiles.Melee;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.Weapons.Melee
{
    public class ReboundTosser : ModItem
    {
        public static readonly SoundStyle
            UseSound = new("Renality/Sounds/Items/GeliticBladeSwing", 2); // please dont sue me calamitymod

        public override void SetDefaults()
        {
            Item.width = 70; // The item texture's width.
            Item.height = 60; // The item texture's height.

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 40;
            Item.knockBack = 2;
            Item.crit = 5;

            Item.value = Item.buyPrice(gold: 1);
            Item.rare = 3;
            Item.UseSound = UseSound;

            Item.shoot = ModContent.ProjectileType<ReboundTosserBlob>();
            Item.shootSpeed = 11f;
        }

        public override void MeleeEffects(Player player, Rectangle hitbox)
        {
            if (Main.rand.NextBool(3))
            {
                // Emit dusts when the sword is swung
                Dust.NewDust(new Vector2(hitbox.X, hitbox.Y), hitbox.Width, hitbox.Height,
                    ModContent.DustType<BogSlimeDust>());
            }
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item155 with { Pitch = 0.5f, Volume = 1f }, position);

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }


        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 9)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 6)
                .AddTile(TileID.Solidifier)
                .Register();
        }
    }
}