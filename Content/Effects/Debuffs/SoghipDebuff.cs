using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;

namespace Renality.Content.Effects.Debuffs
{
    public class SoghipDebuff : ModBuff
    {
        public static readonly int TagDamage = 5;
        public static readonly int TagDamagePercent = 30;
        public static readonly float TagDamageMultiplier = TagDamagePercent / 100f;

        public override void SetStaticDefaults()
        {
            BuffID.Sets.IsATagBuff[Type] = true;
        }
    }

    public class SoghipDebuffNPC : GlobalNPC
    {
        public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
        {
            // Only player attacks should benefit from this buff, hence the NPC and trap checks.
            if (projectile.npcProj || projectile.trap || !projectile.IsMinionOrSentryRelated)
                return;


            // SummonTagDamageMultiplier scales down tag damage for some specific minion and sentry projectiles for balance purposes.
            var projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
            if (npc.HasBuff<SoghipDebuff>())
            {
                // Apply a flat bonus to every hit
                modifiers.FlatBonusDamage += SoghipDebuff.TagDamage * projTagMultiplier;
            }

            // if you have a lot of buffs in your mod, it might be faster to loop over the NPC.buffType and buffTime arrays once, and track the buffs you find, rather than calling HasBuff many times
            if (npc.HasBuff<SoghipDebuff>())
            {
                // Apply the scaling bonus to the next hit, and then remove the buff, like the vanilla firecracker
                modifiers.ScalingBonusDamage += SoghipDebuff.TagDamageMultiplier * projTagMultiplier;
                npc.RequestBuffRemoval(ModContent.BuffType<SoghipDebuff>());
            }
        }
    }
}
