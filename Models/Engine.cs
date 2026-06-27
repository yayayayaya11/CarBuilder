namespace CarBuilder.Models
{
    public class Engine
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Мощность двигателя в лошадиных силах
        public int HorsePower { get; set; }

        // Тип топлива: "Бензин", "Дизель", "Электро"
        public string FuelType { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public override string ToString() => $"{Name} ({HorsePower} л.с., {FuelType})";
    }
}
