using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.ModLoader;

namespace Renality.Content.Dusts
{
    class GelrendSkewerDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.scale = Main.rand.NextFloat(1.1f, 1.3f);
        }

        public override bool Update(Dust dust)
        {
            //update position / rotation
            dust.velocity.Y += 0.05f;
            dust.position += dust.velocity;
            dust.rotation += dust.velocity.X;

            return false;
        }
    }
}
