using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Renality.Content.Items.BogWoodItems;

namespace Renality.Content.Tiles.BogWoodTiles
{
    public class BogWoodWorkbench : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2x1);
            TileObjectData.newTile.CoordinateHeights = new[] { 18 };
            TileObjectData.addTile(Type);

            AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTable);
            AdjTiles = new int[] { TileID.WorkBenches }; // Enables crafting functionality

            AddMapEntry(new Color(90, 130, 100), CreateMapEntryName());

            DustType = DustID.WoodFurniture;
            MineResist = 1f;
            MinPick = 0;

            RegisterItemDrop(ModContent.ItemType<BogWoodWorkbenchItem>());
        }
    }
}
