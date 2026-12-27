using Terraria;
using Terraria.ModLoader;

namespace Renality.Content.Items.Accessories
{
    public class BiofilmNucleotidePlayer : ModPlayer
    {
        public bool biofilmNucleotideEquipped;

        public override void ResetEffects()
        {
            biofilmNucleotideEquipped = false;
        }
    }
}