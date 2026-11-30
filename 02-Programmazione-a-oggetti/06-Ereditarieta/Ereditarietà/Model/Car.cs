namespace Ereditarietà.Model
{
    public class Car : Vehicle
    {
        public int DoorsCount { get; }

        public Car(string brand, string model, int year, string licensePlate, int doorsCount)
            : base(brand, model, year, licensePlate)
        {
            if (doorsCount < 2 || doorsCount > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(doorsCount), "Errore, numero porte non valido: inserire un numero tra 2 e 5");
            }
            DoorsCount = doorsCount;
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()} |\nAuto {DoorsCount} porte";
        }
    }
}
