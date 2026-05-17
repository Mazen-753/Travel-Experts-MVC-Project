using Microsoft.EntityFrameworkCore;
using TravelExperts.Repository.Domain;

namespace TravelExperts.Models.DataManager
{
    public class BookingsManager
    {
        private readonly TravelExpertsContext _context;
        public BookingsManager(TravelExpertsContext context)
        {
            _context = context;
        }
        public List<Bookings> GetAllBookingsByCustomer(int customerId)
        {
            var bookings = _context.Bookings
                .Include(customer => customer.Customer)
                .Include(trip => trip.TripType)
                .Include(package => package.Package)
                .Include(bookingDetail => bookingDetail.BookingDetails)
                .Where(booking => booking.CustomerId == customerId)
                .ToList();

            return bookings;
        }

        public  Bookings Find(int id)
        {
            var booking = _context.Bookings
                .Include(customer => customer.Customer)
                .Include(trip => trip.TripType)
                .Include(package => package.Package)
                .Include(bookingDetail => bookingDetail.BookingDetails)
                .SingleOrDefault(bk => bk.BookingId == id);

            return booking; 
        }
    }
}
