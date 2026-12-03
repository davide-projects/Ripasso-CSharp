namespace Interfacce.Model.Interface
{
    public interface IPrintable
    {
        string DeviceName { get; }
        string Print(string documentContent);
    }
}
