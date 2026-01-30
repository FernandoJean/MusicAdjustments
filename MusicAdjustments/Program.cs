namespace MusicAdjustments
{
    static class Program
    {
        static void Main()
        {
            int op;

            do
            {
                Console.WriteLine();
                Console.WriteLine("*--- Music Adjustments ---*");

                Console.WriteLine("[1] - Inverter nome da música");
                Console.WriteLine("[2] - Obter cantores");
                Console.WriteLine("[3] - Alterar imagem");
                Console.WriteLine("[4] - Sair");
                Console.Write("-> ");

                if (!int.TryParse(Console.ReadLine(), out op))
                {
                    Console.Clear();
                    Console.WriteLine("Opção inválida.");
                    continue;
                }

                switch (op)
                {
                    case 1:
                        InvertMusicNames();
                        break;

                    case 2:
                        ExtractArtists();
                        break;

                    case 3:
                        UpdateCovers();
                        break;

                    case 4:
                        Console.WriteLine();
                        Console.WriteLine("Encerrando...");
                        break;

                    default:
                        Console.WriteLine();
                        Console.WriteLine("Opção não implementada.");
                        break;
                }

            } while (op != 4);
        }

        private static void InvertMusicNames()
        {
            Console.WriteLine();
            Console.Write("Informe o caminho da pasta das músicas: ");
            var path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Caminho inválido.");
                return;
            }

            try
            {
                var inverter = new MusicNameInverter(path);
                inverter.InvertNames();

                Console.WriteLine("Nomes das músicas invertidos com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        private static void ExtractArtists()
        {
            Console.WriteLine();
            Console.WriteLine("Informe o padrão do nome:");
            Console.WriteLine("[1] - Música - Autor");
            Console.WriteLine("[2] - Autor - Música");
            Console.Write("-> ");

            if (!int.TryParse(Console.ReadLine(), out int patternOption) ||
                !Enum.IsDefined(typeof(MusicNamePattern), patternOption))
            {
                Console.WriteLine("Padrão inválido.");
                return;
            }

            Console.Write("Informe o caminho da pasta das músicas: ");
            var path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Caminho inválido.");
                return;
            }

            try
            {
                var pattern = (MusicNamePattern)patternOption;
                var extractor = new MusicArtistExtractor(path, pattern);

                extractor.ExtractArtistsToTxt();

                Console.WriteLine("Arquivo de cantores gerado com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex.Message}");
            }
        }

        private static void UpdateCovers()
        {
            Console.WriteLine();
            Console.WriteLine("Informe o padrão do nome:");
            Console.WriteLine("[1] - Música - Autor");
            Console.WriteLine("[2] - Autor - Música");
            Console.Write("-> ");

            if (!int.TryParse(Console.ReadLine(), out int patternOption) ||
                !Enum.IsDefined(typeof(MusicNamePattern), patternOption))
            {
                Console.WriteLine("Padrão inválido.");
                return;
            }

            Console.Write("Informe o caminho da pasta das músicas: ");
            var path = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(path))
            {
                Console.WriteLine("Caminho inválido.");
                return;
            }

            var pattern = (MusicNamePattern)patternOption;
            var updater = new MusicCoverUpdater(path, pattern);

            if (!updater.EnsureArtistsExtracted())
            {
                Console.WriteLine();
                Console.WriteLine("Arquivo de cantores não encontrado.");
                Console.WriteLine("Extraindo cantores automaticamente...");

                var extractor = new MusicArtistExtractor(path, pattern);
                extractor.ExtractArtistsToTxt();

                Console.WriteLine("Cantores extraídos.");
                Console.WriteLine("Coloque as imagens na pasta 'Images' e execute novamente.");
                return;
            }

            updater.UpdateCovers();
            Console.WriteLine("Capas atualizadas com sucesso!");
        }
    }
}