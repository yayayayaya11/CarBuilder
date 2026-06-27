using System.Collections.Generic;

namespace CarBuilder.Models
{
    // Модель кузова автомобиля.
    public class CarBody
    {
        public int Id { get; set; }

        // Название кузова, например "Седан", "Внедорожник"
        public string Name { get; set; } = string.Empty;

        // Базовый вес кузова в кг - используется для грубой оценки динамики авто
        public int WeightKg { get; set; }

        // Базовая цена кузова
        public decimal Price { get; set; }

        // Список Id двигателей (Engine.Id), которые совместимы именно с этим
        // кузовом. Это и реализует требование "двигателя ПОД кузов":
        // при выборе кузова пользователю будут предложены только те
        // двигатели, которые подходят к этому типу кузова.
        public List<int> CompatibleEngineIds { get; set; } = new();

        public override string ToString() => Name;
    }
}
