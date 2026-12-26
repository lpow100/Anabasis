using Anabasis.Content.Dusts;
using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Threading;
using Terraria;
using Terraria.Chat;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;

namespace Anabasis.Content.Tiles
{
    public class Pyrrhotite : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSpelunker[Type] = true; // The tile will be affected by spelunker highlighting
            Main.tileOreFinderPriority[Type] = 900; // Metal Detector value, see https://terraria.wiki.gg/wiki/Metal_Detector
            Main.tileMergeDirt[Type] = false;
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(41, 51, 102), name);

            DustType = ModContent.DustType<PyrrhotiteDust>();
            HitSound = SoundID.Tink;
            MineResist = 6f;
            MinPick = 235;
        }
    }
}