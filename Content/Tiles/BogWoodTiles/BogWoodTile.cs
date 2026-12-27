using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.ID;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Renality.Content.Items.BogWoodItems;

namespace Renality.Content.Tiles.BogWoodTiles
{
    public class BogWoodTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            Main.tileMergeDirt[Type] = true;

            Main.tileMerge[Type][TileID.Mud] = true;
            Main.tileMerge[TileID.Mud][Type] = true;

            Main.tileMerge[Type][TileID.Grass] = true;
            Main.tileMerge[TileID.Grass][Type] = true;

            // TileObjectData.newTile = new TileObjectData();
            // TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
            // TileObjectData.newTile.AnchorTop = default;
            // TileObjectData.newTile.AnchorBottom = default;
            // TileObjectData.newTile.AnchorLeft = default;
            // TileObjectData.newTile.AnchorRight = default;
            // TileObjectData.newTile.Origin = Point16.Zero;
            // TileObjectData.newTile.CoordinateHeights = new[] { 16 };
            // TileObjectData.addTile(Type);

            AddMapEntry(new Color(90, 130, 100));

            DustType = DustID.WoodFurniture;
            MineResist = 1f;
            MinPick = 0;

            RegisterItemDrop(ModContent.ItemType<BogWoodItem>());
        }
    }
}