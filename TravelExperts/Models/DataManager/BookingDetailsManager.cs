using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TravelExperts.Repository.Domain;

namespace TravelExperts.Models.DataManager
{
    public class BookingDetailsManager
    {
        public static List<BookingDetails> GetAllBookingsDetailsByBookingId(int bookingId)
        {
            // open connection 
            var context = new TravelExpertsContext();

            var bookingDetails = context.BookingDetails
                .Include(b => b.Booking)
                .Include(b => b.Region)
                .Where(b => b.BookingId == bookingId)
                .ToList();

            return bookingDetails;
        }
    }
}
