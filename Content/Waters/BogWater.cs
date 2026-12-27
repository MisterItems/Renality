using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Microsoft.Xna.Framework;

namespace Renality.Content.Waters
{
    public class BogWater : ModWaterStyle
    {
        public override int ChooseWaterfallStyle() => ModContent.Find<ModWaterfallStyle>("Renality/BogWaterflow").Slot;
        public override int GetSplashDust() => 102;
        public override int GetDropletGore() => 102;
        public override Color BiomeHairColor() => Color.Gainsboro;
    }
}
