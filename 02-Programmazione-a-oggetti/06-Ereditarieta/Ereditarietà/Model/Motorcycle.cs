namespace Ereditarietà.Model
{
    public class Motorcycle : Vehicle
    {
        public int EngineDisplacementCc { get; }


        public Motorcycle(string brand, string model, int year, string licensePlate, int engineDisplacementCc)
            : base(brand, model, year, licensePlate)
        {
            if (engineDisplacementCc <= 0 || engineDisplacementCc > 3000)
            {
                throw new ArgumentOutOfRangeException(nameof(engineDisplacementCc), "Errore: La cilindrata deve essere tra 0 e fino a 3000");
            }
            EngineDisplacementCc = engineDisplacementCc;
        }

        public override string GetDescription()
        {
            return $"{base.GetDescription()} |\nCilindrata Moto: {EngineDisplacementCc} cc";
        }
    }
}
