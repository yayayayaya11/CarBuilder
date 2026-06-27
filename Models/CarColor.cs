namespace CarBuilder.Models
{
    public class CarColor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; } // некоторые цвета (например, особые) могут стоить дороже

        public override string ToString() => Name;
    }
}
