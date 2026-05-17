using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelExperts.Models;
using TravelExperts.Models.DataManager;
using TravelExperts.Repository.Domain;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TravelExperts.Controllers
{
    public class BookingsController : Controller
    {
        private readonly TravelExpertsContext _context;
        private readonly BookingsManager _bookingsManager;
        public BookingsController(TravelExpertsContext contex,
            BookingsManager bookingsManager)
        {
            _context = contex;
            _bookingsManager = bookingsManager;
        }

        // return all booking specific to one user
        public async Task<IActionResult> Index()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return NotFound();

            var bookings = await _context.Bookings
                .Include(b => b.Customer)
                .Include(p => p.Package)
                .Include(tp => tp.TripType)
                .Where(b => b.CustomerId == customerId.Value)
                .ToListAsync();
            return View(bookings);
        }

        public ActionResult BookingHistory()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return NotFound();
            var bookings = _bookingsManager.GetAllBookingsByCustomer(customerId.Value)
                .Select(bk => new BookingsModel
                {
                    BookingId = bk.BookingId,
                    BookingDate = bk.BookingDate,
                    BookingNo = bk.BookingNo,
                    TravelerCount = bk.TravelerCount,
                    CustomerId = bk.Customer.CustFirstName,
                    TripTypeId = bk.TripType.Ttname,
                    PackageId = bk.Package.PkgName
                }).ToList();

            return View(bookings);
        }

        public decimal TotalOwing(decimal amount)
        {
            decimal total = 0;
            total += amount;
            return total;
        }

        // return all booking specific one customer
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var bookings = await _context.Bookings
                .Include(c => c.Customer)
                .Include(c => c.Package)
                .Include(c => c.TripType)
                .FirstOrDefaultAsync(p => p.BookingId == id);
            if (bookings == null)
                return NotFound();
            return View(bookings);
        }


        //Create
        public IActionResult Create(int? packageId)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
            {
                return RedirectToAction("Login", "Customers", new
                {
                    returnUrl = Url.Action("Create", "Bookings", new { packageId = packageId })
                });
            }
            ViewData["PackageId"] = new SelectList(_context.Packages, "PackageId", "PkgName", packageId);
            ViewData["TripTypeId"] = new SelectList(_context.TripTypes, "TripTypeId", "Ttname");

            var model = new Bookings
            {
                PackageId = packageId
            };

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("TravelerCount,TripTypeId,PackageId")] Bookings bookings)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");

            if (!_context.Customers.Any(c => c.CustomerId == customerId))
            {
                return Content($"INVALID CUSTOMER ID: {customerId}");
            }
            if (customerId == null)
                return RedirectToAction("Login", "Customers");
            bookings.BookingDate = DateTime.Now;
            bookings.BookingNo = GenerateBookingNo();
            bookings.CustomerId = customerId.Value;

            ModelState.Remove("BookingDate");
            ModelState.Remove("BookingNo");
            ModelState.Remove("CustomerId");
            ModelState.Remove("Customer");
            ModelState.Remove("Package");
            ModelState.Remove("TripType");

            if (ModelState.IsValid)
            {
                _context.Add(bookings);

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PackageId"] = new SelectList(_context.Packages, "PackageId", "PkgName", bookings.PackageId);
            ViewData["TripTypeId"] = new SelectList(_context.TripTypes, "TripTypeId", "Ttname", bookings.TripTypeId);
            return View(bookings);
        }

        private string GenerateBookingNo()
        {
            var random = new Random();
            return "TE" + random.Next(1000, 9999);
        }

        //Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var bookings = await _context.Bookings.FindAsync(id);
            if (bookings == null)
                return NotFound();

            ViewData["TripTypeId"] = new SelectList(_context.TripTypes, "TripTypeId", "Ttname", bookings.TripTypeId);
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
    [Bind("BookingId,BookingDate,BookingNo,TravelerCount,TripTypeId")]
    Bookings bookings)
        {
            if (id != bookings.BookingId)
                return NotFound();
            ModelState.Remove("CustomerId");
            ModelState.Remove("PackageId");
            ModelState.Remove("Customer");
            ModelState.Remove("Package");
            ModelState.Remove("TripType");

            if (ModelState.IsValid)
            {
                var bookingInDb = await _context.Bookings.FindAsync(id);
                if (bookingInDb == null)
                    return NotFound();

                // ✅ انقل التعديلات يدوياً
                bookingInDb.BookingDate = bookings.BookingDate;
                bookingInDb.BookingNo = bookings.BookingNo;
                bookingInDb.TravelerCount = bookings.TravelerCount;
                bookingInDb.TripTypeId = bookings.TripTypeId;

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TripTypeId"] = new SelectList(_context.TripTypes, "TripTypeId", "Ttname", bookings.TripTypeId);
            return View(bookings);
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }

        // Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var bookings = await _context.Bookings
                .Include(c => c.Customer)
                .Include(p => p.Package)
                .Include(tp => tp.TripType)
                .FirstOrDefaultAsync(c => c.BookingId == id);
            if (bookings == null)
                return NotFound();

            return View(bookings);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
                return NotFound();
            else
            {
                _context.Bookings.RemoveRange(booking);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(int? id)
        {
            return _context.Bookings.Any(p => p.BookingId == id);

        }
    }
}
