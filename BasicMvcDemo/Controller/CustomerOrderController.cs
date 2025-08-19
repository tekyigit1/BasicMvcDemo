using Microsoft.AspNetCore.Mvc;
using BasicMvcDemo.Models;
using BasicMvcDemo.ViewModels;

namespace BasicMvcDemo.Controllers
{
    public class CustomerOrdersController : Controller
    {
        public IActionResult Index()
        {
            // Örnek müşteri
            var customer = new Customer
            {
                Id = 1,
                FirstName = "Kevser",
                LastName = "Tekyiğit",
                Email = "kevser.tekyigit2@gmail.com"
            };

            // Örnek siparişler
            var orders = new List<Order>
            {
                new Order { Id = 101, ProductName = "Kulaklık", Price = 1499.90m, Quantity = 1 },
                new Order { Id = 102, ProductName = "Klavye",   Price = 899.50m,  Quantity = 2 },
                new Order { Id = 103, ProductName = "Mouse",    Price = 399.00m,  Quantity = 1 }
            };

            // ViewModel’i doldur
            var vm = new CustomerOrderViewModel
            {
                Customer = customer,
                Orders = orders
            };

            // View'a gönder
            return View(vm);
        }
    }
}
