namespace Enum_Record
{

    public enum OrderStatus
    {
        Pending,
        Confirmed,
        Shipped,
        Delivered,
        Cancelled
    }

    public record Order
    {
        public string OrderId { get; } = string.Empty;
        public decimal Amount { get; }
        public OrderStatus Status { get; private set; }


        public Order(string orderId, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(orderId))
            {
                throw new ArgumentException("Errore: Order Id richiesto!", nameof(orderId));
            }
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Il numero deve essere maggiore di 0");
            }
            OrderId = orderId.Trim();
            Amount = amount;
            Status = OrderStatus.Pending;
        }

        public (bool Success, string Message) ChangeStatus(OrderStatus newStatus)
        {
            if (newStatus == Status)
            {

                return (false, "L'ordine è già in questo stato");
            }

            bool isValidTransition = (Status, newStatus) switch
            {
                (OrderStatus.Pending, OrderStatus.Confirmed or OrderStatus.Cancelled) => true,
                (OrderStatus.Confirmed, OrderStatus.Shipped or OrderStatus.Cancelled) => true,
                (OrderStatus.Shipped, OrderStatus.Delivered) => true,
                _ => false
            };

            if (!isValidTransition)
            {
                return (false, $"Transizione da {Status} a {newStatus} non consentita");
            }
                OrderStatus previousStatus = Status;
                Status = newStatus;
                return (true, $"Passaggio da {previousStatus} a {Status} completato");
        }

        public string GetSummary()
        {
            return $"Riepilogo Ordine\n" +
                $"OrderId: {OrderId}\n" +
                $"Amount: {Amount:F2} €\n" +
                $"Stato Ordine: {Status}";
        }
    }
}
