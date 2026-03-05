using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BestBikeApp.Models;

namespace BestBikeApp.Controllers;

public class HomeController : Controller
{
    private List<Bike> GetBikes()
    {
        return new List<Bike>
        {
            new Bike
            {
                Id = 1,
                Name = "Mountain Beast Pro",
                Category = "Montaña",
                Price = 899.99m,
                Description = "Bicicleta de montaña de alta rendimiento con suspensión de doble brazo",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=500&h=500&fit=crop",
                Stock = 5,
                Rating = 4.8
            },
            new Bike
            {
                Id = 2,
                Name = "Urban Glide",
                Category = "Urbana",
                Price = 549.99m,
                Description = "Bicicleta urbana ligera y versátil para desplazamientos diarios",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=500&h=500&fit=crop",
                Stock = 12,
                Rating = 4.5
            },
            new Bike
            {
                Id = 3,
                Name = "Road Racer Elite",
                Category = "Ruta",
                Price = 1299.99m,
                Description = "Bicicleta de carretera profesional para ciclistas experimentados",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=500&h=500&fit=crop",
                Stock = 3,
                Rating = 4.9
            },
            new Bike
            {
                Id = 4,
                Name = "Hybrid Flex",
                Category = "Híbrida",
                Price = 699.99m,
                Description = "Bicicleta híbrida versátil para terreno mixto y ocio",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=500&h=500&fit=crop",
                Stock = 8,
                Rating = 4.6
            },
            new Bike
            {
                Id = 5,
                Name = "BMX Stunt King",
                Category = "BMX",
                Price = 399.99m,
                Description = "Bicicleta BMX robusta para trucos y acrobacias",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=500&h=500&fit=crop",
                Stock = 15,
                Rating = 4.4
            },
            new Bike
            {
                Id = 6,
                Name = "Electric Commuter",
                Category = "Eléctrica",
                Price = 1899.99m,
                Description = "Bicicleta eléctrica con batería de larga duración para desplazamientos eficientes",
                ImageUrl = "https://images.unsplash.com/photo-1558618666-fcd25c85cd64?w=500&h=500&fit=crop",
                Stock = 2,
                Rating = 4.7
            }
        };
    }

    public IActionResult Index()
    {
        var bikes = GetBikes();
        return View(bikes);
    }

    public IActionResult Details(int id)
    {
        var bikes = GetBikes();
        var bike = bikes.FirstOrDefault(b => b.Id == id);
        
        if (bike == null)
            return NotFound();
        
        return View(bike);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
