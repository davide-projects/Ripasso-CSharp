namespace Polimorfismo.Model
{
    public class Rectangle : Shape
    {
        public double Width { get; }
        public double Height { get; }

        public Rectangle(double width, double height)
            : this("Rettangolo", width, height) { }

        public Rectangle(string name, double width, double height)
            : base(name)
        {
            if (!double.IsFinite(width))
            {
                throw new ArgumentOutOfRangeException(nameof(width), "Errore: la larghezza del rettangolo non può essere un valore infinito o NaN");
            }

            if (!double.IsFinite(height))
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Errore: l'altezza del rettangolo non può essere un valore infinito o NaN");
            }

            if (width <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(width), "Errore: la larghezza del rettangolo deve essere un valore positivo");
            }
            

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Errore: l'altezza del rettangolo deve essere un valore positivo");
            }

            Width = width;
            Height = height;
        }

        public override double CalculateArea() => Width * Height;

        public override string GetDescription()
        {
            return $"{Name} ha una larghezza di {Width:F2} e un'altezza di {Height:F2} - L'area è di {CalculateArea():F2}.";
        }
    }
}
