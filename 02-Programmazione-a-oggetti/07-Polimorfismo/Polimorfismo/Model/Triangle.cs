namespace Polimorfismo.Model
{
    public class Triangle : Shape
    {
        public double BaseTriangle { get; }
        public double Height { get; }

        public Triangle(double baseTriangle, double height)
            : this("Triangolo", baseTriangle, height) { }

        public Triangle(string name, double baseTriangle, double height)
            : base(name)
        {
            if (!double.IsFinite(baseTriangle))
            {
                throw new ArgumentOutOfRangeException(nameof(baseTriangle), "Errore: la base del triangolo non può essere un valore infinito o NaN");
            }

            if (!double.IsFinite(height))
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Errore: l'altezza del triangolo non può essere un valore infinito o NaN");
            }

            if (baseTriangle <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseTriangle), "Errore: la base del triangolo deve essere un valore positivo");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Errore: l'altezza del triangolo deve essere un valore positivo");
            }
            BaseTriangle = baseTriangle;
            Height = height;
        }

        public override double CalculateArea() => 0.5 * BaseTriangle * Height;

        public override string GetDescription()
        {
            return $"{Name} ha una base di {BaseTriangle:F2} e un'altezza di {Height:F2} - L'area è di {CalculateArea():F2}.";
        }
    }
}
