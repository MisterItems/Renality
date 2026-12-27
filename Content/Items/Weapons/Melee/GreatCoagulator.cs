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
    public class GreatCoagulator : ModItem
    {
        public static readonly SoundStyle
            UseSound = new("Renality/Sounds/Items/GeliticBladeSwing", 2); // please dont sue me calamitymod

        public override void SetDefaults()
        {
            Item.width = 80; // The item texture's width.
            Item.height = 80; // The item texture's height.

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 20;
            Item.useAnimation = 35;
            Item.autoReuse = true;

            Item.DamageType = DamageClass.Melee;
            Item.damage = 50;
            Item.knockBack = 12;
            Item.crit = 2;

            Item.value = Item.buyPrice(gold: 1);
            Item.rare = 3;
            Item.UseSound = UseSound;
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

        // public override bool? UseItem(Player player)
        // {
        //     return base.UseItem(player);
        // }

        public override void HoldItem(Player player)
        {
            player.statDefense += 15;
        }

        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damageDone)
        {
            SoundEngine.PlaySound(SoundID.Item4, player.Center);


            IEntitySource source = player.GetSource_ItemUse(Item);
            int type = ModContent.ProjectileType<GreatCoagulatorShard>();
            int damage = 15; // matching RottenScrew's own projectile damage
            float knockback = 0f; // matching RottenScrew's own knockback

            for (int i = 0; i < 4; i++)
            {
                Vector2 spawnPos = player.Center; // starts from player center
                Vector2 initialVel = Vector2.UnitY * -6f; // initial direction upward (overridden by the projectile's own AI)

                Projectile.NewProjectile(source, spawnPos, initialVel, type, damage, knockback, player.whoAmI);
            }
        }

        // Please see Content/ExampleRecipes.cs for a detailed explanation of recipe creation.
        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 6)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 11)
                .AddTile(TileID.Solidifier)
                .Register();
        }
    }
}