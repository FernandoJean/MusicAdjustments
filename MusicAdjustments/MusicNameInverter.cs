using MusicAdjustments.Helpers;

namespace MusicAdjustments
{
    public sealed class MusicNameInverter
    {
        private readonly string _folderPath;

        public MusicNameInverter(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                throw new ArgumentException("O caminho da pasta não pode ser vazio.");
            }

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Pasta não encontrada: {folderPath}");
            }

            _folderPath = folderPath;
        }

        public void InvertNames()
        {
            var musicFiles = Directory.GetFiles(_folderPath, "*.*", SearchOption.TopDirectoryOnly).Where(MusicFileHelper.IsMusicFile);

            foreach (var filePath in musicFiles)
            {
                TryInvertFileName(filePath);
            }
        }

        private static void TryInvertFileName(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath)!;
            var extension = Path.GetExtension(filePath);
            var fileName = Path.GetFileNameWithoutExtension(filePath);

            var parts = fileName.Split(" - ");

            if (parts.Length != 2)
            {
                return;
            }

            var invertedName = $"{parts[1]} - {parts[0]}{extension}";
            var newPath = Path.Combine(directory, invertedName);

            if (File.Exists(newPath))
            {
                return;
            }

            File.Move(filePath, newPath);
        }
    }
}
