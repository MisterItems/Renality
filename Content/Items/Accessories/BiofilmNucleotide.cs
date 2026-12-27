using Renality.Content.Items.Materials;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.Accessories
{
    public class BiofilmNucleotide : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 44;
            Item.height = 40;

            Item.accessory = true;

            Item.value = Item.sellPrice(gold: 1);
            Item.rare = 3;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ModContent.ItemType<GloomiteBar>(), 4)
                .AddIngredient(ModContent.ItemType<DenseOoze>(), 7)
                .AddTile(TileID.Solidifier)
                .Register();
        }

        public override void UpdateAccessory(Player player, bool hideVisual)
        {
            player.GetDamage(DamageClass.Summon) += 0.07f; // +7% minion damage
            player.maxMinions += 1; // +1 summon slot

            player.GetModPlayer<BiofilmNucleotidePlayer>().biofilmNucleotideEquipped = true;
        }
    }
}