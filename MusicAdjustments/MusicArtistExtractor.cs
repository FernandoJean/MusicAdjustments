using MusicAdjustments.Helpers;

namespace MusicAdjustments
{
    public sealed class MusicArtistExtractor
    {
        private readonly string _musicFolderPath;
        private readonly MusicNamePattern _pattern;

        public MusicArtistExtractor(string musicFolderPath, MusicNamePattern pattern)
        {
            if (string.IsNullOrWhiteSpace(musicFolderPath))
            {
                throw new ArgumentException("O caminho da pasta não pode ser vazio.");
            }

            if (!Directory.Exists(musicFolderPath))
            {
                throw new DirectoryNotFoundException($"Pasta não encontrada: {musicFolderPath}");
            }

            _musicFolderPath = musicFolderPath;
            _pattern = pattern;
        }

        public void ExtractArtistsToTxt()
        {
            var musicFiles = Directory
                .GetFiles(_musicFolderPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(MusicFileHelper.IsMusicFile)
                .ToList();

            var artists = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in musicFiles)
            {
                var artist = ExtractArtistFromFileName(file);

                if (!string.IsNullOrWhiteSpace(artist))
                {
                    artists.Add(artist);
                }
            }

            if (artists.Count == 0)
            {
                throw new InvalidOperationException("Nenhum cantor encontrado.");
            }

            var outputFolder = GetFilesFolderPath();
            Directory.CreateDirectory(outputFolder);

            var folderName = new DirectoryInfo(_musicFolderPath).Name;
            var outputPath = Path.Combine(outputFolder, $"Cantores-{folderName}.txt");

            File.WriteAllLines(outputPath, artists.OrderBy(a => a));
        }

        private string? ExtractArtistFromFileName(string filePath)
        {
            var fileName = Path.GetFileNameWithoutExtension(filePath);
            var parts = fileName.Split(" - ");

            if (parts.Length != 2)
            {
                return null;
            }

            return _pattern == MusicNamePattern.MusicAuthor
                ? parts[1] // Música - Autor
                : parts[0]; // Autor - Música
        }

        private static string GetFilesFolderPath()
        {
            var baseDir = AppContext.BaseDirectory;
            var dir = new DirectoryInfo(baseDir);

            while (dir != null && dir.GetFiles("*.csproj").Length == 0)
            {
                dir = dir.Parent;
            }

            if (dir == null)
            {
                throw new InvalidOperationException("Não foi possível localizar a raiz do projeto.");
            }

            return Path.Combine(dir.FullName, "Files");
        }
    }
}
