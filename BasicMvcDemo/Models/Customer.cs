namespace BasicMvcDemo.Models
{
    public class Customer
    {
        public int Id { get; set; }              // Müşteri kimliği
        public string FirstName { get; set; } = ""; // Ad
        public string LastName { get; set; } = ""; // Soyad
        public string Email { get; set; } = ""; // E-posta
    }
}
