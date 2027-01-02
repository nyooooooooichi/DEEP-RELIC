namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ChangeMusic = 295;
        public string MusicTrack()
        {
            if (save.musicMuted || launchFailed) return "";
            if (launching) return "Title";
            if (page == Story) return "Opening";
            if (page == Result) return success ? "Clear" : "Home";
            if (!IsBoard()) return "Home";
            if (trainingRun || openingLesson) return "Tutorial";
            if (mode == Rush || (bossOut && !bossDead && cave == 0)) return "Boss";
            if (cave > 0 || floor >= 11) return "Depths";
            return "Battle";
        }

        public float EffectsVolume()
        {
            return save.sound ? save.effectsLevel * 0.01f : 0;
        }

        public float MusicVolume()
        {
            return save.musicMuted ? 0 : TrackLevel() * (save.musicLevel * 0.01f);
        }

        private float TrackLevel()
        {
            if (page == Pause || page == Retreat || page == Choice) return 0.12f;
            if (ride > 0) return 0.17f;
            if (page == Story) return 0.19f;
            return 0.26f;
        }
    }
}
