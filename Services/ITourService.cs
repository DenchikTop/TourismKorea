// ITourService.cs
using TourismKorea.Models;

namespace TourismKorea.Services
{
    public interface ITourService
    {
        List<Tour> GetAllTours();
        Tour? GetTourById(int id);
        List<Tour> GetToursByCategory(string category);
        List<Tour> GetPopularTours();
        void AddBooking(Booking booking);

        List<Client> GetAllClients();  // Обратите внимание - этого метода нет в вашем TourService!
        Client? GetClientById(int id); // И этого тоже нет!
        void AddClient(Client client);
        void UpdateClient(Client client);
        (int totalClients, int totalBookings, int vipClients, decimal totalRevenue) GetStatistics();
    }
}