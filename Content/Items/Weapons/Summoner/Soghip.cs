using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Projectiles.Summoner;
using Renality.Content.Effects.Debuffs;

namespace Renality.Content.Items.Weapons.Summoner
{
    public class Soghip : ModItem
    {
        public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(SoghipDebuff.TagDamagePercent);

        public override void SetDefaults()
        {
            // Call this method to quickly set some of the properties below.
            //Item.DefaultToWhip(ModContent.ProjectileType<ExampleWhipProjectileAdvanced>(), 20, 2, 4);

            Item.autoReuse = true;
            Item.DamageType = DamageClass.SummonMeleeSpeed;
            Item.damage = 43;
            Item.knockBack = 10;
            Item.rare = ItemRarityID.Orange;


            Item.shoot = ModContent.ProjectileType<SoghipProjectile>();
            Item.shootSpeed = 4;

            Item.useStyle = ItemUseStyleID.Swing;
            Item.useTime = 30;
            Item.useAnimation = 30;
            Item.UseSound = SoundID.Item152;
            Item.channel = true; // This is used for the charging functionality. Remove it if your whip shouldn't be chargeable.
            Item.noMelee = true;
            Item.noUseGraphic = true;

            Item.value = Item.sellPrice(gold: 2);
        }

        // Makes the whip receive melee prefixes
        public override bool MeleePrefix()
        {
            return true;
        }
    }
}
