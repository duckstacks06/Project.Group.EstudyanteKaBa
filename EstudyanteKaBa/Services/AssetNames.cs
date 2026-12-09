using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstudyanteKaBa.Services
{
    // Every resource name lives HERE, so a typo is fixed in one place.
    // Each value must match the Name column in Resources.resx EXACTLY (case-sensitive).
    public static class AssetNames
    {
        // Backgrounds (Images)
        public const string BgMenu = "bg_menu";
        public const string BgOffice = "bg_office";
        public const string BgEnding = "bg_end";

        // Characters (Images): "portrait_" + the visitor's name, e.g. portrait_Juan
        public const string PortraitPrefix = "portrait_";
        public const string PortraitDefault = "portrait_default";

        // Voices (Audio, WAV): "voice_" + the visitor's name, e.g. voice_Juan
        public const string VoicePrefix = "voice_";
        public const string VoiceDefault = "voice_default";
        public const string VoiceDefaultVariantPrefix = "voice_defaultN";

        // Sound effects (Audio, WAV)
        public const string SfxClick = "sfx_click";
        public const string SfxCorrect = "sfx_correct";
        public const string SfxWrong = "sfx_wrong";

        // Music (Files, MP3)
        public const string MusicMenu = "music_menu";
        public const string MusicGame = "music_game";
        public const string MusicEnding = "music_end";

        // Interface icons
        public const string IconArrowUp = "icon_arrowup";
        public const string IconArrowLeft = "icon_arrowleft";
        public const string IconArrowDown = "icon_arrowdown";
        public const string IconBook = "icon_book";
        public const string IconCheck = "icon_check";
        public const string IconWrong = "icon_wrong";
        public const string Icon_ID = "icon_id";
        public const string Icon_Tablet = "icon_tablet";

        // Elements for Hovers
        public const string HoverLedger = "hover_ledger";
        public const string HoverID = "hover_id";
    }
}
