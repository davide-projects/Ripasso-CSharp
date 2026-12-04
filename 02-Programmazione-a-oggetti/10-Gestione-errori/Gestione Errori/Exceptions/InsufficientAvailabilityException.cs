namespace Gestione_Errori.Exceptions
{
    public class InsufficientAvailabilityException : InvalidOperationException
    {
        public int RequestedQuantity { get; }
        public int AvailableQuantity { get; }

        public InsufficientAvailabilityException(int requestedQuantity, int availableQuantity)
            : base($"\nDisponibilità insufficiente: " +
                  $"richiesti {requestedQuantity}, " +
                  $"disponibili {availableQuantity}.")
        {
            RequestedQuantity = requestedQuantity;
            AvailableQuantity = availableQuantity;
        }
    }
}
