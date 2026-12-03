namespace Polimorfismo.Model
{
    public class Circle : Shape
    {
        public double Radius { get; }

        public Circle(double radius) : this("Cerchio", radius) { }

        public Circle(string name, double radius)
            : base(name)
        {
            if (!double.IsFinite(radius))
            {
                throw new ArgumentOutOfRangeException(nameof(radius), "Errore: il raggio del cerchio non può essere un valore infinito o NaN");
            }

            if (radius <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), "Errore: il raggio del cerchio deve essere un valore positivo");
            }

            Radius = radius;
        }

        public override double CalculateArea() => Math.PI * Math.Pow(Radius, 2);

        public override string GetDescription()
        {
            return $"{Name} ha un raggio di {Radius:F2} - L'area è di {CalculateArea():F2}.";
        }
    }
}
