namespace CarBuilder.Models
{
    // Модель пользователя (как и в задании 2 - пароль хранится простым
    // текстом для упрощения, без хеширования).
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
    }
}
