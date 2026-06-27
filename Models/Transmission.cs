namespace CarBuilder.Models
{
    public class Transmission
    {
        public int Id { get; set; }

        // Например: "Механическая", "Автоматическая", "Вариатор"
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public override string ToString() => Name;
    }
}
