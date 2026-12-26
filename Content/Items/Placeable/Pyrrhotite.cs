using Anabasis.Content.Tiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Anabasis.Content.Items.Placeable
{
    public class Pyrrhotite : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 253;
        }

        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Pyrrhotite>());
            Item.width = 16;
            Item.height = 16;
        }
    }
}