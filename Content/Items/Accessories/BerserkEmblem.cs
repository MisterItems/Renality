using System.Collections.Generic;
using Renality.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.Accessories
{
    public class BerserkEmblem : ModItem
    {
        private static DamageClass trueMeleeDamageClass;
        private static bool searchedForTrueMelee;

        public override void SetDefaults()
        {
            Item.width = 28;
            Item.height = 28;

            Item.accessory = true;

            Item.value = Item.sellPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            if (PlayerHasDecimatorEmblem(player))
                return; // no stats from this accessory while Decimater Emblem is also equipped

            if (!searchedForTrueMelee)
            {
                searchedForTrueMelee = true;

                if (ModLoader.TryGetMod("CalamityMod", out Mod calamity))
                {
                    ModContent.TryFind("CalamityMod/TrueMeleeDamageClass", out trueMeleeDamageClass);
                }
            }

            if (trueMeleeDamageClass != null)
            {
                player.GetDamage(trueMeleeDamageClass) += 0.65f;
                player.GetDamage(DamageClass.Melee) -= 0.25f;
            }
        }

        private static bool PlayerHasDecimatorEmblem(Player player)
        {
            int decimaterType = ModContent.ItemType<DecimatorEmblem>();

            // Accessory slots are indices 3-9 in player.armor; 10+ are vanity/dye slots
            for (int i = 3; i < 10; i++)
            {
                if (player.armor[i].type == decimaterType)
                    return true;
            }

            return false;
        }

        public override void ModifyTooltips(List<TooltipLine> tooltips)
        {
            if (!ModLoader.HasMod("CalamityMod"))
            {
                tooltips.Add(new TooltipLine(Mod, "CalamityMissingNote",
                    "(Note, item does not work correctly without Calamity)")
                {
                    OverrideColor = new Microsoft.Xna.Framework.Color(255, 120, 120)
                });
            }
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.WarriorEmblem, 1)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.RangerEmblem, 1)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.SorcererEmblem, 1)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
            CreateRecipe()
                .AddIngredient(ItemID.SummonerEmblem, 1)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 5)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}