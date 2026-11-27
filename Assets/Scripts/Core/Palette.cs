using UnityEngine;

namespace SkyRelicQuest
{
    /// <summary>
    /// Single source of truth for the Sky Relic Quest color palette (Art Bible).
    /// Every material, light, skybox, particle, and UI element reads from here.
    /// </summary>
    public static class Palette
    {
        // Environment & Terrain
        public static readonly Color GrassDay = Hex("#5FA85B");
        public static readonly Color GrassSunset = Hex("#8E8C46");
        public static readonly Color GrassNight = Hex("#3B6B68");

        public static readonly Color StoneLight = Hex("#C8BFA8");
        public static readonly Color StoneWarm = Hex("#B89578");
        public static readonly Color StoneDark = Hex("#4B5568");
        public static readonly Color WoodPlank = Hex("#9A6B43");
        public static readonly Color MetalPlatform = Hex("#7E8FA6");

        public static readonly Color WaterDay = Hex("#2A8FCC");
        public static readonly Color WaterSunset = Hex("#2D6B8E");
        public static readonly Color WaterNight = Hex("#16304B");

        public static readonly Color TreeFoliageDay = Hex("#4B8F4C");
        public static readonly Color TreeTrunk = Hex("#7D5233");
        public static readonly Color Boulder = Hex("#7A818E");

        // Characters & NPCs
        public static readonly Color PlayerPrimary = Hex("#E06D3B");
        public static readonly Color PlayerSecondary = Hex("#F5E6CA");
        public static readonly Color PlayerAccent = Hex("#2B3A4A");

        public static readonly Color EnemyPrimary = Hex("#D9414B");
        public static readonly Color EnemyDark = Hex("#2C2330");
        public static readonly Color NpcFriendly = Hex("#3CC4B0");

        // Collectibles & Interactables
        public static readonly Color RelicGold = Hex("#FFC83D");
        public static readonly Color RelicGlow = Hex("#FFE27A");
        public static readonly Color TotemStone = Hex("#7B8596");
        public static readonly Color TotemActive = Hex("#4CE8B8");
        public static readonly Color PortalArch = Hex("#8D877C");
        public static readonly Color PortalLocked = Hex("#D97A2B");
        public static readonly Color PortalOpen = Hex("#3DF2E0");

        // Lighting & Sky per Time-of-Day
        public static readonly Color KeyLightDay = Hex("#FFF2DC");
        public static readonly Color AmbientSkyDay = Hex("#8EC5FC");
        public static readonly Color AmbientEquatorDay = Hex("#C9D9E8");
        public static readonly Color AmbientGroundDay = Hex("#4A3D34");
        public static readonly Color SkyTintDay = Hex("#6EB5F5");
        public static readonly Color SkyGroundDay = Hex("#4B647D");

        public static readonly Color KeyLightSunset = Hex("#FFBC80");
        public static readonly Color AmbientSkySunset = Hex("#E88D67");
        public static readonly Color AmbientEquatorSunset = Hex("#8B6575");
        public static readonly Color AmbientGroundSunset = Hex("#332433");
        public static readonly Color SkyTintSunset = Hex("#E57F58");
        public static readonly Color SkyGroundSunset = Hex("#402D3E");

        public static readonly Color KeyLightNight = Hex("#A8C8FF");
        public static readonly Color AmbientSkyNight = Hex("#243B6B");
        public static readonly Color AmbientEquatorNight = Hex("#1B294A");
        public static readonly Color AmbientGroundNight = Hex("#101524");
        public static readonly Color SkyTintNight = Hex("#1E3158");
        public static readonly Color SkyGroundNight = Hex("#0E1526");

        // UI Shell & HUD
        public static readonly Color UiPanelBg = Hex("#161E2E", 0.88f);
        public static readonly Color UiPanelCard = Hex("#1F2A40", 0.92f);
        public static readonly Color UiPanelBorder = Hex("#46608A", 1f);
        public static readonly Color UiButtonNormal = Hex("#273A59", 1f);
        public static readonly Color UiButtonHover = Hex("#3A5683", 1f);
        public static readonly Color UiButtonAccent = Hex("#E06D3B", 1f);
        public static readonly Color UiTextLight = Hex("#F7F4EA", 1f);
        public static readonly Color UiTextMuted = Hex("#B8C4D8", 1f);
        public static readonly Color UiDanger = Hex("#E8545E", 1f);
        public static readonly Color UiSuccess = Hex("#4CD495", 1f);
        public static readonly Color UiSliderTrack = Hex("#0F1521", 1f);
        public static readonly Color FadeScrim = Hex("#0C121E", 1f);
        public static readonly Color ShadowTint = Hex("#0C121E", 0.7f);

        private static Color Hex(string html, float alpha = 1f)
        {
            if (ColorUtility.TryParseHtmlString(html, out Color parsed))
            {
                parsed.a = alpha;
                return parsed;
            }
            return new Color(0.5f, 0.5f, 0.5f, alpha);
        }
    }
}
