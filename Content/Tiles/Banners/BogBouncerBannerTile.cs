using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace Renality.Content.Tiles.Banners
{
    public class BogBouncerBannerTile : ModBannerTile
    {
        public override void SetStaticDefaults()
        {
            base.SetStaticDefaults();
            TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Banners, 0));
            TileObjectData.addTile(Type);
            AddMapEntry(new Color(90, 130, 100));
        }
    }
}