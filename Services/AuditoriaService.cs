namespace SistemaDeportivo.Services
{
    public class AuditoriaService : IAuditoriaService
    {
        private readonly object _lock = new();
        private readonly string _rutaArchivo;

        public AuditoriaService(IWebHostEnvironment environment)
        {
            var carpeta = Environment.GetEnvironmentVariable("LOG_DIR") ??
                Path.Combine(Path.GetTempPath(), "SistemaDeportivo", "Logs");
            Directory.CreateDirectory(carpeta);
            _rutaArchivo = Path.Combine(carpeta, "auditoria.log");
        }

        public void Registrar(string accion, string detalle)
        {
            var linea = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {accion} | {detalle}{Environment.NewLine}";

            lock (_lock)
            {
                File.AppendAllText(_rutaArchivo, linea);
            }
        }
    }
}
