using Renality.Content.Tiles.Banners;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Renality.Content.Items.Banners
{
    public class BogBouncerBanner : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<BogBouncerBannerTile>());
            Item.width = 12;
            Item.height = 24;
            Item.maxStack = 999;
            Item.rare = ItemRarityID.White;
            Item.value = Item.buyPrice(0, 0, 10, 0);
        }
    }
}