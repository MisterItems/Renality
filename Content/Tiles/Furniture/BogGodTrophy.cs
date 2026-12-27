using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Microsoft.Xna.Framework;
using Renality.Content.Items.FurnitureItems;
using Renality.Content.Items.BogWoodItems;

namespace Renality.Content.Tiles.Furniture
{
    class BogGodTrophy : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileLavaDeath[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true; // Necessary since Style3x3Wall uses AnchorWall  
            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3Wall);
            TileObjectData.newTile.StyleHorizontal = true;
            TileObjectData.newTile.StyleWrapLimit = 36;
            TileObjectData.addTile(Type);
            DustType = 7;
            AddMapEntry(new Color(120, 85, 60));

            RegisterItemDrop(ModContent.ItemType<BogGodTrophyItem>());
        }

        //public override void KillMultiTile(int i, int j, int frameX, int frameY)
        //{
        //    int item = 0;
        //    switch (frameX / 54)
        //    {
        //        case 0:
        //            item = ModContent.ItemType<BogGodTrophyItem>();
        //            break;
        //        case 1:
        //            item = ModContent.ItemType<PuritySpiritTrophy>();
        //            break;
        //        case 2:
        //            item = ModContent.ItemType<BunnyTrophy>();
        //            break;
        //        case 3:
        //            item = ModContent.ItemType<TreeTrophy>();
        //            break;
        //    }
        //    if (item > 0)
        //    {
        //        Item.NewItem(new Terraria.DataStructures.EntitySource_TileBreak(i, j), i * 16, j * 16, 48, 48, item);
        //    }
        //}
    }
}
