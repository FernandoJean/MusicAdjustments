using MusicAdjustments.Helpers;
using TagLib;
using File = System.IO.File;
using TagFile = TagLib.File;

namespace MusicAdjustments
{
    public sealed class MusicCoverUpdater
    {
        private readonly string _musicFolderPath;
        private readonly MusicNamePattern _pattern;

        public MusicCoverUpdater(string musicFolderPath, MusicNamePattern pattern)
        {
            if (!Directory.Exists(musicFolderPath))
            {
                throw new DirectoryNotFoundException($"Pasta não encontrada: {musicFolderPath}");
            }

            _musicFolderPath = musicFolderPath;
            _pattern = pattern;
        }

        public bool EnsureArtistsExtracted()
        {
            var filesFolder = ProjectPathResolver.GetFilesFolderPath();
            var folderName = new DirectoryInfo(_musicFolderPath).Name;
            var artistsFile = Path.Combine(filesFolder, $"Cantores-{folderName}.txt");

            return File.Exists(artistsFile);
        }

        public void UpdateCovers()
        {
            var filesFolder = ProjectPathResolver.GetFilesFolderPath();
            var imagesFolder = ProjectPathResolver.GetImagesFolderPath();

            var folderName = new DirectoryInfo(_musicFolderPath).Name;
            var artistsFile = Path.Combine(filesFolder, $"Cantores-{folderName}.txt");

            if (!File.Exists(artistsFile))
            {
                throw new InvalidOperationException("Arquivo de cantores não encontrado.");
            }

            var musicWithoutImage = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var musicFiles = Directory
                .GetFiles(_musicFolderPath, "*.*", SearchOption.TopDirectoryOnly)
                .Where(MusicFileHelper.IsMusicFile)
                .ToList();

            foreach (var music in musicFiles)
            {
                var artist = ExtractArtistFromFileName(music);

                if (string.IsNullOrWhiteSpace(artist))
                {
                    continue;
                }

                var imagePath = FindImageForArtist(imagesFolder, artist);

                if (imagePath == null)
                {
                    musicWithoutImage.Add(Path.GetFileNameWithoutExtension(music));
                    continue;
                }

                ApplyCover(music, imagePath);
            }

            if (musicWithoutImage.Count != 0)
            {
                var outputPath = Path.Combine(
                    filesFolder,
                    $"MusicWithoutImage-{folderName}.txt"
                );

                File.WriteAllLines(outputPath, musicWithoutImage.OrderBy(m => m));
            }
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
                ? parts[1].Trim()
                : parts[0].Trim();
        }

        private static string? FindImageForArtist(string imagesFolder, string artist)
        {
            var extensions = new[] { ".jpg", ".jpeg", ".png" };

            foreach (var ext in extensions)
            {
                var path = Path.Combine(imagesFolder, artist + ext);

                if (File.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }

        private static void ApplyCover(string musicPath, string imagePath)
        {
            using var file = TagFile.Create(musicPath);

            var picture = new Picture(imagePath)
            {
                Type = PictureType.FrontCover,
                Description = "Cover",
                MimeType = GetMimeType(imagePath)
            };

            file.Tag.Pictures = [picture];
            file.Save();
        }

        private static string GetMimeType(string imagePath)
        {
            return Path.GetExtension(imagePath).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                _ => "image/jpeg"
            };
        }
    }
}
