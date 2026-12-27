using System;
using Terraria.ID;
using Terraria.Localization;
using Terraria;
using Terraria.ModLoader;
using Renality.Content.Items.Materials;

namespace Renality.Content.Items.GloomiteItems
{
    [AutoloadEquip(EquipType.Head)]
    class GloomiteHelmet : ModItem
    {
        public static readonly int DefenseBonus = 4;
        public static LocalizedText SetBonusText { get; private set; }

        public override void SetStaticDefaults()
        {
            SetBonusText = this.GetLocalization("SetBonus").WithFormatArgs(DefenseBonus);
        }

        public override void SetDefaults()
        {
            Item.width = 22;
            Item.height = 22;
            Item.value = Item.sellPrice(silver: 50);
            Item.rare = ItemRarityID.Green;
            Item.defense = 6;
        }

        public override bool IsArmorSet(Item head, Item body, Item legs)
        {
            return body.type == ModContent.ItemType<GloomiteBreastplate>() && legs.type == ModContent.ItemType<GloomiteGreaves>();
        }

        public override void UpdateArmorSet(Player player)
        {
            player.setBonus = SetBonusText.Value;
            player.statDefense += DefenseBonus;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 12)
                .AddTile(TileID.Anvils)
                .Register();
        }
    }
}