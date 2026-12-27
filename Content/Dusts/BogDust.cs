using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ModLoader;
using Terraria;

namespace Renality.Content.Dusts
{
    public class BogDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.scale = Main.rand.NextFloat(0.9f, 1.2f);
        }

        public override bool Update(Dust dust)
        {
            //update position / rotation
            dust.velocity.Y += 0.1f;
            dust.position += dust.velocity;
            dust.rotation += dust.velocity.X;

            if (dust.customData is int timeLeft)
            {
                timeLeft--;
                dust.customData = timeLeft;

                if (timeLeft <= 0)
                {
                    dust.active = false; // kill it
                }
            }

            // Optional: fade out smoothly
            dust.scale *= 0.98f;
            dust.alpha += 4;

            return false;
        }
    }
}
