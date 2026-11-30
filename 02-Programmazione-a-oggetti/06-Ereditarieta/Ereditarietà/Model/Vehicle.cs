namespace Ereditarietà.Model
{
    public abstract class Vehicle
    {
        public string Brand { get; } = string.Empty;
        public string Model { get; } = string.Empty;
        public int Year { get; }
        public string LicensePlate { get; } = string.Empty;

        protected Vehicle(string brand, string model, int year, string licensePlate)
        {
            int maxYear = DateTime.Now.Year + 1;

            if (string.IsNullOrWhiteSpace(brand))
            {
                throw new ArgumentException("Errore: Brand richiesto", nameof(brand));
            }
            if (string.IsNullOrWhiteSpace(model))
            {
                throw new ArgumentException("Errore: Modello richiesto", nameof(model));
            }
            if (year < 1886 || year > maxYear)
            {
                throw new ArgumentOutOfRangeException(nameof(year), $"Anno non valido (deve essere tra 1886 e {maxYear}).");
            }
            if (string.IsNullOrWhiteSpace(licensePlate))
            {
                throw new ArgumentException("Errore: Targa richiesta", nameof(licensePlate));
            }

            Brand = brand.Trim();
            Model = model.Trim();
            Year = year;
            LicensePlate = licensePlate.Trim().ToUpperInvariant();
        }

        public virtual string GetDescription()
        {
            return $"Brand: {Brand}" +
                $"\nModello:{Model}" +
                $"\nAnno di immatricolazione: ({Year})" +
                $"\nTarga: {LicensePlate}";
        }
    }
}
