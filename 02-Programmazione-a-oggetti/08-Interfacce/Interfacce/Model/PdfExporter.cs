using Interfacce.Model.Interface;

namespace Interfacce.Model
{
    public class PdfExporter : IPrintable
    {
        public string DeviceName { get; private set; }
        public string OutputFolder { get; private set; }

        public PdfExporter(string deviceName, string outputFolder)
        {
            if (string.IsNullOrWhiteSpace(deviceName))
            {
                throw new ArgumentException("Errore: nome del dispositivo richiesto", nameof(deviceName));
            }
            if (string.IsNullOrWhiteSpace(outputFolder))
            {
                throw new ArgumentException("Errore: cartella di output richiesta", nameof(outputFolder));
            }
            DeviceName = deviceName.Trim();
            OutputFolder = outputFolder.Trim();
        }

        public string Print(string documentContent)
        {
            if (string.IsNullOrWhiteSpace(documentContent))
            {
                throw new ArgumentException("Errore: contenuto del documento richiesto", nameof(documentContent));
            }
            return $"[Esportatore PDF - {DeviceName}]\n" +
                $"Esportazione completata in {OutputFolder}: {documentContent.Trim()}";
        }
    }
}
