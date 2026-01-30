namespace MusicAdjustments.Helpers
{
    public static class MusicFileHelper
    {
        public static bool IsMusicFile(string filePath)
        {
            var ext = Path.GetExtension(filePath).ToLowerInvariant();

            return ext is ".mp3" or ".flac" or ".wav" or ".m4a";
        }
    }
}
