using Gestione_Errori.Exceptions;

namespace Gestione_Errori.Services
{
    public class BookingService
    {
        public string ServiceName { get; } = string.Empty;
        public int TotalCapacity { get; }
        public int AvailableQuantity { get; private set; }
        public int BookedQuantity => TotalCapacity - AvailableQuantity;

        public BookingService(string serviceName, int totalCapacity)
        {
            if (string.IsNullOrWhiteSpace(serviceName))
            {
                throw new ArgumentException("\nErrore: Nome servizio richiesto", nameof(serviceName));
            }
            if (totalCapacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(totalCapacity), "\nErrore: Inserire almeno valore 1");
            }

            ServiceName = serviceName.Trim();
            TotalCapacity = totalCapacity;
            AvailableQuantity = totalCapacity;
        }

        public string Reserve(int quantity, BookingType bookingType = BookingType.Standard)
        {
            if (!Enum.IsDefined(typeof(BookingType), bookingType))
            {
                throw new ArgumentException("\nErrore: Tipo di prenotazione non valida", nameof(bookingType));
            }
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "\nErrore: Inserire almeno valore 1");
            }
            if (bookingType == BookingType.Group && quantity < 5)
            {
                throw new ArgumentException("\nErrore: Una prenotazione di gruppo richiede almeno 5 unità", nameof(bookingType));
            }
            if (quantity > AvailableQuantity)
            {
                throw new InsufficientAvailabilityException(quantity, AvailableQuantity);
            }
            else
            {
                AvailableQuantity -= quantity;
            }
            Console.WriteLine();
            return $"Prenotazione [{bookingType}] confermata per '{ServiceName}'\n" +
                $"{quantity} posti riservati " +
                $"(disponibili: {AvailableQuantity}/{TotalCapacity}).";
        }
    }
    public enum BookingType
    {
        Standard,
        Vip,
        Group
    }
}
