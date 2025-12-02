using Microsoft.AspNetCore.Mvc;
using TourismKorea.Models;
using TourismKorea.Services;

namespace TourismKorea.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITourService _tourService;

        public HomeController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public IActionResult Index()
        {
            var popularTours = _tourService.GetPopularTours();
            ViewBag.Categories = new[] { "Туры в Сеул", "Храмы", "Активности", "Приватные туры", "Спецпредложения" };
            return View(popularTours);
        }

        public IActionResult Tours(string category)
        {
            List<Tour> tours;
            if (!string.IsNullOrEmpty(category))
            {
                tours = _tourService.GetToursByCategory(category);
                ViewBag.Category = category;
            }
            else
            {
                tours = _tourService.GetAllTours();
            }

            ViewBag.Categories = new[] { "Туры в Сеул", "Храмы", "Активности", "Приватные туры", "Спецпредложения" };
            return View(tours);
        }

        public IActionResult TourDetail(int id)
        {
            var tour = _tourService.GetTourById(id);
            if (tour == null) return NotFound();
            return View(tour);
        }

        public IActionResult ClientDatabase()
        {
            var clients = _tourService.GetAllClients();
            var stats = _tourService.GetStatistics();
            ViewBag.Statistics = stats;
            return View(clients);
        }

        [HttpPost]
        public IActionResult AddClient(Client client)
        {
            if (ModelState.IsValid)
            {
                _tourService.AddClient(client);
                TempData["SuccessMessage"] = "Клиент успешно добавлен!";
            }
            return RedirectToAction("ClientDatabase");
        }

        [HttpPost]
        public IActionResult UpdateClientStatus(int clientId, int status)
        {
            var client = _tourService.GetClientById(clientId);
            if (client != null)
            {
                client.Status = (ClientStatus)status;
                _tourService.UpdateClient(client);
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpPost]
        public IActionResult UpdateClientNotes(int clientId, string notes)
        {
            var client = _tourService.GetClientById(clientId);
            if (client != null)
            {
                client.Notes = notes;
                _tourService.UpdateClient(client);
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }

        [HttpGet]
        public IActionResult Booking(int tourId)
        {
            var tour = _tourService.GetTourById(tourId);
            if (tour == null) return NotFound();

            var booking = new Booking { TourId = tourId };
            ViewBag.Tour = tour;
            return View(booking);
        }

        [HttpPost]
        public IActionResult Booking(Booking booking)
        {
            if (ModelState.IsValid)
            {
                var tour = _tourService.GetTourById(booking.TourId);
                if (tour != null)
                {
                    booking.TotalPrice = tour.Price * booking.NumberOfPeople;
                    _tourService.AddBooking(booking);
                    TempData["SuccessMessage"] = "Бронирование успешно оформлено!";
                    return RedirectToAction("BookingConfirmation", new { id = booking.TourId });
                }
            }

            var tourData = _tourService.GetTourById(booking.TourId);
            ViewBag.Tour = tourData;
            return View(booking);
        }

        public IActionResult BookingConfirmation(int id)
        {
            var tour = _tourService.GetTourById(id);
            ViewBag.Tour = tour;
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
