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

namespace Renality.Content.Items.Weapons.Melee
{
    class GelrendSplitter : ModItem
    {
        public override void SetDefaults()
        {
            Item.damage = 86;
            Item.knockBack = 4f;
            Item.useStyle = ItemUseStyleID.Rapier;
            Item.useAnimation = 30;
            Item.useTime = 30;
            Item.width = 48;
            Item.height = 52;
            Item.UseSound = SoundID.Item1;
            Item.DamageType = DamageClass.MeleeNoSpeed;
            Item.autoReuse = false;
            Item.noUseGraphic = true;
            Item.noMelee = true;

            Item.rare = 3;
            Item.value = Item.sellPrice(gold : 2);

            Item.shoot = ModContent.ProjectileType<GelrendSplitterProjectile>();
            Item.shootSpeed = 8f;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            SoundEngine.PlaySound(SoundID.Item73 with { Pitch = 0.5f, Volume = 1f }, position);

            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

    }
}
