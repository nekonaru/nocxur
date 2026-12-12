namespace Nocxur.Core
{
    // Hand-off object between the menu scene and the arena scene.
    // Static on purpose: the menu writes the selection, the arena reads it once.
    public static class SessionConfig
    {
        public static string CharacterId = "lira";
        public static string AreaId = "hutanSenja";
        public static string TrialId = "none";
        public static string RestoreJson;
        public static bool ResumeFromRestore;
        public static bool DailyNight;
    }
}
