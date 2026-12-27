using System;
using Terraria;
using Terraria.ModLoader;

namespace Renality.Content.Dusts
{
    class BogSlimeDust : ModDust
    {
        public override void OnSpawn(Dust dust)
        {
            dust.scale = Main.rand.NextFloat(1f, 1.3f);
            dust.customData = 60; // lifetime in ticks (1 second at 60fps)
        }

        public override bool Update(Dust dust)
        {
            // Apply motion
            dust.velocity.Y += 0.1f;
            dust.position += dust.velocity;
            dust.rotation += dust.velocity.X / 2;

            // Reduce lifetime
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

            return false; // stop vanilla update
        }
    }
}
