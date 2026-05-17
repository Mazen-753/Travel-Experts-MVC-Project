using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using TravelExperts.Models;
using TravelExperts.Models.DataManager;
using TravelExperts.Repository.Domain;

namespace TravelExperts.Controllers
{
    public class CustomersController : Controller
    {
        private readonly TravelExpertsContext _context;
        private readonly CustomerProfileManager _customerManager;
        private readonly BookingsManager _bookingsManager;
        public CustomersController(TravelExpertsContext contex,
            CustomerProfileManager customerManage,
            BookingsManager bookingsManager)
        {
            _context = contex;
            _customerManager = customerManage;
            _bookingsManager = bookingsManager;
        }

        [HttpGet]

        //Register 
        public ViewResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserViewModel user)
        {
            if (!ValidateUser(user))
            {
                ViewBag.msg = "validation failed, please fill in valid information and try again.";
                return View("Register", user);
            }
            else
            {
                var newCust = new Customers
                {
                    CustLastName = user.CustLastName,
                    CustFirstName = user.CustFirstName,
                    CustBusPhone = Regex.Replace(user.CustBusPhone, @"[-.]", ""),
                    CustPostal = user.CustPostal.Replace('-', ' ').ToUpper(),
                    CustHomePhone = user.CustHomePhone != null ? Regex.Replace(user.CustHomePhone, @"[-.]", "") : null,
                    CustAddress = user.CustAddress,
                    CustCity = user.CustCity,
                    CustCountry = user.CustCountry,
                    CustEmail = user.CustEmail,
                    CustProv = user.CustProv.ToUpper(),
                    Password = user.Password,
                    Username = user.username
                };
                try
                {
                    await _customerManager.Add(newCust);
                    ViewBag.success = "Congratulations! Your account is active now, please log in.";
                    return View("Login");
                }
                catch (Exception ex)
                {
                    var reason = ex.InnerException?.Message ?? ex.Message;
                    ViewBag.msg = "Registration failed: " + reason;
                    return View("Register", user);
                }
            }
        }

        //Login 
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["returnUrl"] = returnUrl;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel login, string returnUrl = null)
        {
            if(login.username == "admin" && login.password == "admin123")
            {
                var adminCustomer = new Customers
                {
                    CustomerId = 0,
                    CustFirstName = "Admin",
                    CustLastName = "1",
                    CustEmail = "admin@system.com",
                    CustHomePhone = "N/A",
                    CustBusPhone = "N/A",
                    CustAddress = "Admin Control",
                    CustCity = "System",
                    CustProv = "AdminLand",
                    CustPostal = "12345",
                    CustCountry = "AdminCountry",
                    Username = "admin"
                };
                HttpContext.Session.SetString("IsAdmin", "true");
                HttpContext.Session.SetString("Username", login.username);
                HttpContext.Session.SetObject("Login", adminCustomer);
                HttpContext.Session.SetInt32("CustomerId", 1);

                return RedirectToAction("DefaultDashboard", "Dashboards");
            }
            var cust = await _customerManager.CompareLogin(login.username, login.password);
            if(cust != null)
            {
                HttpContext.Session.SetString("IsAdmin", "false");
                HttpContext.Session.SetString("Username", cust.Username);
                HttpContext.Session.SetObject("Login", cust);
                HttpContext.Session.SetInt32("CustomerId", cust.CustomerId);

                if (!string.IsNullOrEmpty(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("index", "Home");
            }
            else
            {
                ViewBag.msg = "Sorry, username or password is invalid.";
                ViewData["ReturnUrl"] = returnUrl;
                return View("Login");
            }
        }

        //Log Out
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        
        //Profile 
        public IActionResult Profile()
        {
            var customer = HttpContext.Session.GetObject<Customers>("Login");
            if (customer == null)
                return RedirectToAction("Login");
            return View(customer);
        }

        public ActionResult CustomerHistory()
        {
            var cust = HttpContext.Session.GetObject<Customers>("Login");
            if(cust != null)
            {
                int id = cust.CustomerId;
                var booking = _bookingsManager.GetAllBookingsByCustomer(id)
                    .Select(bk => new BookingsModel
                    {
                        BookingId = bk.BookingId,
                        BookingDate = bk.BookingDate ?? DateTime.MinValue,
                        BookingNo = bk.BookingNo,
                        TravelerCount = bk.TravelerCount ?? 0,
                        CustomerId = bk.Customer.CustFirstName,
                        TripTypeId = bk.TripType.Ttname,
                        PackageId = bk.Package.PkgName,
                        Price = Math.Round((decimal)((bk.Package?.PkgBasePrice ?? 0) + (bk.Package?.PkgAgencyCommission ?? 0)), 0)
                    }).ToList();
                return View(booking);
            }
            else
            {
                return RedirectToAction("Login", "Customers");
            }
        }

        public ActionResult BookingDetail(int id)
        {
            var booking = _context.Bookings
            .Include(b => b.Package)
            .Include(b => b.Customer)
            .Include(b => b.TripType)
            .FirstOrDefault(b => b.BookingId == id);
            if (booking == null)
                return NotFound();
            var a = new BookingsModel
            {
                BookingId = booking.BookingId,
                BookingNo = booking.BookingNo,
                PkgStartDate = booking.Package.PkgStartDate,
                PkgEndDate = booking.Package.PkgEndDate,
                TravelerCount = booking.TravelerCount,
                CustomerId = booking.Customer.CustFirstName,
                TripTypeId = booking.TripType.Ttname,
                PkgDesc = booking.Package.PkgDesc,
                PackageId = booking.Package.PkgName,
                Price = Math.Round((booking.Package.PkgBasePrice + (booking.Package.PkgAgencyCommission ?? 0)) * Convert.ToDecimal(booking.TravelerCount), 0)
            };
            return View(a);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound();

            ViewData["AgentId"] = new SelectList(_context.Agents,
                "AgentId", "AgentId", customer.AgentId);
            return View(customer); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("CustomerId,CustFirstName,CustLastName,CustAddress,CustCity,CustProv,CustPostal,CustCountry,CustHomePhone,CustBusPhone,CustEmail")]
            Customers customers)
        {
            if (id != customers.CustomerId)
                return NotFound();
            ModelState.Remove("Agent");
            ModelState.Remove("AgentId");
            ModelState.Remove("Username");
            ModelState.Remove("Password");
            ModelState.Remove("Bookings");

            if (ModelState.IsValid)
            {
                try
                {
                    var customerInDb = await _context.Customers.FindAsync(id);

                    if (customerInDb == null)
                        return NotFound();

                    customerInDb.CustFirstName = customers.CustFirstName;
                    customerInDb.CustLastName = customers.CustLastName;
                    customerInDb.CustAddress = customers.CustAddress;
                    customerInDb.CustCity = customers.CustCity;
                    customerInDb.CustProv = customers.CustProv;
                    customerInDb.CustPostal = customers.CustPostal;
                    customerInDb.CustCountry = customers.CustCountry;
                    customerInDb.CustHomePhone = customers.CustHomePhone;
                    customerInDb.CustBusPhone = customers.CustBusPhone;
                    customerInDb.CustEmail = customers.CustEmail;

                    await _context.SaveChangesAsync();

                    HttpContext.Session.SetObject("Login", customerInDb);

                    return RedirectToAction(nameof(Profile));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customers.CustomerId))
                        return NotFound();
                    else
                        throw;
                }
            }
            ViewData["AgentId"] = new SelectList(_context.Agents,
                "AgentId", "AgentId", customers.AgentId);
            return View(customers); 
        }

        // retrun all customer details
        public async Task<IActionResult> Index()
        {
            var TravelExpertsContext = _context.Customers.Include(c => c.Agent);
            return View(await TravelExpertsContext.ToListAsync());
        }

        //Details for one customer 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var customer = await _context.Customers
                .Include(c => c.Agent)
                .FirstOrDefaultAsync(p => p.CustomerId == id);
            if (customer == null)
                return NotFound();
            return View(customer);
        }

        //Create
        public IActionResult Create()
        {
            ViewData["AgentId"] = new SelectList(_context.Agents,
                "AgentId", "AgentId");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CustomerId,CustFirstName,CustLastName,CustAddress,CustCity,CustProv,CustPostal,CustCountry,CustHomePhone,CustBusPhone,CustEmail,AgentId,Username,Password")]
            Customers customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AgentId"] = new SelectList(_context.Agents,
                "AgentId", "AgentId", customer.AgentId);
            return View(customer);
        }

        // Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();
            var customers = await _context.Customers
                .Include(c => c.Agent)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
            if (customers == null)
                return NotFound();

            return View(customers);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound();
            else
            {
                var booking = _context.Bookings
                    .Where(b => b.CustomerId == id);
                _context.Bookings.RemoveRange(booking);

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
        private bool ValidateUser(UserViewModel user)
        {
            bool isValid = true;
            var phoneNumber = @"^(010||011||012||015)[0-9]{8}$";
            var ZipRegex = @"^\d{5}$";

            if(user.CustLastName == "" || user.CustFirstName == "" ||
                user.Password != user.ConfirmPassword ||
                !Regex.IsMatch(user.CustHomePhone, phoneNumber) ||
                !Regex.IsMatch(user.CustPostal, ZipRegex))
            {
                isValid = false; 
            }
            return isValid; 
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }

        public decimal TotalOwing(decimal amount)
        {
            decimal total = 0;
            total += amount;
            return total;
        }
    }
}
