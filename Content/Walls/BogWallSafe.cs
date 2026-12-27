using Terraria;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;
using Terraria.ID;

namespace Renality.Content.Walls
{
    public class BogWallSafe : ModWall
    {
        public override void SetStaticDefaults()
        {
            DustType = DustID.Mud;
            AddMapEntry(new Color(40, 50, 40));
            Main.wallHouse[Type] = true;
        }
    }
}
