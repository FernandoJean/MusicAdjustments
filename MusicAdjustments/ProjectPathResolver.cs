namespace MusicAdjustments
{
    public static class ProjectPathResolver
    {
        public static string GetProjectRoot()
        {
            var dir = new DirectoryInfo(AppContext.BaseDirectory);

            while (dir != null && dir.GetFiles("*.csproj").Length == 0)
            {
                dir = dir.Parent;
            }

            if (dir == null)
            {
                throw new InvalidOperationException("Raiz do projeto não encontrada.");
            }

            return dir.FullName;
        }

        public static string GetFilesFolderPath()
        {
            return Path.Combine(GetProjectRoot(), "Files");
        }

        public static string GetImagesFolderPath()
        {
            return Path.Combine(GetProjectRoot(), "Images");
        }
    }
}
