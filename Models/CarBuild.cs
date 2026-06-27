using System;

namespace CarBuilder.Models
{
    // Модель готовой (сохранённой) сборки автомобиля.
    // Для простоты мы не храним здесь только Id частей, а сразу сохраняем
    // "снимок" (снапшот) всех характеристик в виде готовых текстов и чисел.
    // Это удобно: при просмотре чужих сборок не нужно заново искать
    // детали по каталогу - все характеристики уже лежат прямо в сборке.
    public class CarBuild
    {
        public int Id { get; set; }

        // Логин владельца сборки - чтобы понимать, кто её создал
        public string OwnerUsername { get; set; } = string.Empty;

        // Название сборки, которое придумал пользователь, например "Мой зимний вариант"
        public string BuildName { get; set; } = string.Empty;

        public string BodyName { get; set; } = string.Empty;
        public int BodyWeightKg { get; set; }

        public string EngineName { get; set; } = string.Empty;
        public int HorsePower { get; set; }
        public string FuelType { get; set; } = string.Empty;

        public string TransmissionName { get; set; } = string.Empty;

        public string ColorName { get; set; } = string.Empty;

        // Итоговая цена сборки = сумма цен всех выбранных частей
        public decimal TotalPrice { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
