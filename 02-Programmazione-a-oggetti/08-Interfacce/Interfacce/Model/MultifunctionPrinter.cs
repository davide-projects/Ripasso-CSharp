using Interfacce.Model.Interface;

namespace Interfacce.Model
{
    public class MultifunctionPrinter : IPrintable, IScannable
    {

        public string DeviceName { get; private set; }
        public MultifunctionPrinter(string deviceName)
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
            return $"[Stampante Multifunzione - {DeviceName}]\n" +
                $"Stampa completata: {documentContent.Trim()}";
        }

        public string Scan(string documentName)
        {
            if (string.IsNullOrWhiteSpace(documentName))
            {
                throw new ArgumentException("Errore: nome del documento richiesto", nameof(documentName));
            }
            return $"[Scanner - {DeviceName}]\n" +
                $"Scansione completata: {documentName.Trim()}";
        }
    }
}
