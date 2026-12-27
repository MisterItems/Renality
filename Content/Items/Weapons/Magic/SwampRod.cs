using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Renality.Content.Projectiles.Magic;
using Renality.Content.Items.BogWoodItems;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items.Weapons.Magic
{
    public class SwampRod : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
            Item.damage = 18;
            Item.DamageType = DamageClass.Magic;
            Item.mana = 8;
            Item.width = 40;
            Item.height = 40;
            Item.useTime = 19;
            Item.useAnimation = 19;
            Item.staff[Type] = true;
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.noMelee = true;
            Item.knockBack = 5f;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = 2;
            Item.UseSound = SoundID.Item20;
            Item.autoReuse = true;

            Item.shoot = ModContent.ProjectileType<SwampRodProjectile>();
            Item.shootSpeed = 2.5f;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 12)
                .AddIngredient(ItemID.Emerald, 2)
                .AddTile(TileID.WorkBenches)
                .Register();
        }
    }
}