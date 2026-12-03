using Interfacce.Model.Interface;

namespace Interfacce.Model
{
    public class LaserPrinter : IPrintable
    {
        public string DeviceName { get; private set; }

        public LaserPrinter(string deviceName)
        {
            if (string.IsNullOrWhiteSpace(deviceName))
            {
                throw new ArgumentException("Errore: nome del dispositivo richiesto", nameof(deviceName));
            }
            DeviceName = deviceName.Trim();
        }

        public string Print(string documentContent)
        {
            if (string.IsNullOrWhiteSpace(documentContent))
            {
                throw new ArgumentException("Errore: contenuto del documento richiesto", nameof(documentContent));
            }
            return $"[Stampante Laser - {DeviceName}]\n" +
                $"Stampa completata: {documentContent.Trim()}";
        }
    }
}
