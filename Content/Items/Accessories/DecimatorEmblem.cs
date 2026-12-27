using System.Collections.Generic;
using Renality.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.Accessories
{
    public class DecimatorEmblem : ModItem
    {
        private static DamageClass trueMeleeDamageClass;
        private static bool searchedForTrueMelee;

        public override void SetDefaults()
        {
            Item.width = 60;
            Item.height = 18;

            Item.accessory = true;

            Item.value = Item.sellPrice(gold: 1);
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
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
                player.GetDamage(trueMeleeDamageClass) += 1.05f;
                player.GetCritChance(DamageClass.Generic) += 8;
                player.GetDamage(DamageClass.Melee) -= 0.5f;
            }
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
                .AddIngredient(ModContent.ItemType<BerserkEmblem>(), 1)
                .AddIngredient(ItemID.EyeoftheGolem, 1)
                .AddTile(TileID.TinkerersWorkbench)
                .Register();
        }
    }
}