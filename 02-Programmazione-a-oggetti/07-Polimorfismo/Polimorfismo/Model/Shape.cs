namespace Polimorfismo.Model
{
    public abstract class Shape
    {
        public string Name { get; } = string.Empty;


        protected Shape(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Errore: il nome della forma non può essere vuoto", nameof(name));
            }
            Name = name.Trim();
        }

        public abstract double CalculateArea();
        public virtual string GetDescription()
        {
            return $"{Name} - Area: {CalculateArea():F2}";
        }
    }
}
