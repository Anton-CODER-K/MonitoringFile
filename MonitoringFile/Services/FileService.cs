namespace MonitoringFile.Services
{
    public class FileService
    {
        private readonly string _filePath;

        public FileService(IConfiguration configuration)
        {
            _filePath = configuration["FileSettings:FilePath"];
        }

        public int CountLines()
        {
            if (!File.Exists(_filePath))
                return 0;
            return File.ReadLines(_filePath).Count();
        }

        public (byte[] file, string fileName)? Export()
        {
            if (!File.Exists(_filePath))
                return null;

            var directory = Path.GetDirectoryName(_filePath)!;
            var fileName = Path.GetFileName(_filePath);

            var outDir = Path.Combine(directory, "out");

            if (!Directory.Exists(outDir))
                Directory.CreateDirectory(outDir);

            var newName = $"{DateTime.Now:yyyy.MM.dd_HH.mm}_{fileName}";
            var newPath = Path.Combine(outDir, newName);

            File.Move(_filePath, newPath);

            var bytes = File.ReadAllBytes(newPath);

            return (bytes, newName);
        }

    }
}
