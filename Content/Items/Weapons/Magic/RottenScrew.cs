using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Renality.Content.Projectiles.Magic;

namespace Renality.Content.Items.Weapons.Magic
{
    public class RottenScrew : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 26;
            Item.mana = 45;
            Item.DamageType = DamageClass.Magic;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.useStyle = ItemUseStyleID.Swing;
            Item.noMelee = true;
            Item.knockBack = 4f;
            Item.value = Item.sellPrice(gold: 2);
            Item.rare = ItemRarityID.Orange;
            Item.UseSound = SoundID.Item1;
            Item.autoReuse = true;
            Item.shoot = ModContent.ProjectileType<RottenScrewProjectile>();
            Item.shootSpeed = 0f;

            Item.UseSound = SoundID.Item77;
        }

        public override bool Shoot(Player player, Terraria.DataStructures.EntitySource_ItemUse_WithAmmo source,
            Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            for (int i = 0; i < 8; i++)
            {
                Vector2 spawnPos = player.Center; // starts from player center
                Vector2 initialVel = Vector2.UnitY * -1f; // initial direction upward (will be overridden by AI)
                Projectile.NewProjectile(source, spawnPos, initialVel, type, damage, knockback, player.whoAmI);
            }

            return false; // Prevents tModLoader from shooting the default projectile
        }
    }
}