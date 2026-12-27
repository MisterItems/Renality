using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Renality.Content.Walls
{
    public class BogWoodWall : ModWall
    {
        public override void SetStaticDefaults()
        {
            Main.wallHouse[Type] = true;
            DustType = DustID.WoodFurniture;
            AddMapEntry(new Color(90, 70, 50), CreateMapEntryName());
        }
    }
}
