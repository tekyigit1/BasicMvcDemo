namespace BasicMvcDemo.Models
{
    public class Order
    {
        public int Id { get; set; }                 // Sipariş kimliği
        public string ProductName { get; set; } = ""; // Ürün adı
        public decimal Price { get; set; }          // Fiyat (decimal)
        public int Quantity { get; set; }           // Miktar
    }
}
