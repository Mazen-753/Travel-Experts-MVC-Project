using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TravelExperts.Models;
using TravelExperts.Repository.Domain;

namespace TravelExperts.Controllers
{
    public class PackagesController : Controller
    {
        private readonly TravelExpertsContext _context;
        //public object PackagesManager { get; private set; }

        public PackagesController(TravelExpertsContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }
        public IActionResult Index()
        {
            var packages = _context.Packages
                .AsNoTracking()
                .Select(pck => new PackagesModel
                {
                    PackageId = pck.PackageId,
                    PkgName = pck.PkgName,
                    PkgStartDate = pck.PkgStartDate,
                    PkgEndDate = pck.PkgEndDate,
                    PkgDesc = pck.PkgDesc,
                    PkgBasePrice = pck.PkgBasePrice,
                    PkgAgencyCommission = pck.PkgAgencyCommission

                }).ToList();
            return View(packages);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var packages = await _context.Packages
                .FirstOrDefaultAsync(m => m.PackageId == id);
            if (packages == null)
                return NotFound();
            return View(packages);
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("index", "Home");
            }
            return View();
        }

        //Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create
            ([Bind("PkgName", "PkgStartDate", "PkgEndDate", "PkgDesc", "PkgBasePrice", "PkgAgencyCommission")]
            Packages package)
        {
            if (!IsAdmin())
                return RedirectToAction("index", "Home");

            if (!package.PkgStartDate.HasValue || !package.PkgEndDate.HasValue)
            {
                ModelState.AddModelError("", "Start and End date are required");
                return View(package);
            }

            if (package.PkgEndDate <= package.PkgStartDate)
                ModelState.AddModelError("", "End date must be after Start date");

            if (package.PkgStartDate.Value.Year < 1753 || package.PkgEndDate.Value.Year < 1753)
            {
                ModelState.AddModelError("", "Invalid date value");
            }

            if (!ModelState.IsValid)
            {
                return View(package);
            }

            _context.Packages.Add(package);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("index", "Home");
            if (id == null)
                return NotFound();

            var package = await _context.Packages.FindAsync(id);
            if (package == null)
                return NotFound();
            return View(package);
        }

        // Edit 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("PackageId","PkgName", "PkgStartDate", "PkgEndDate", "PkgDesc", "PkgBasePrice", "PkgAgencyCommission")]
            Packages package)
        {
            if (!IsAdmin())
                return RedirectToAction("index", "Home");
            if (id != package.PackageId)
                return NotFound();
            if (package.PkgStartDate.HasValue && package.PkgEndDate.HasValue)
            {
                if (package.PkgEndDate <= package.PkgStartDate)
                    ModelState.AddModelError("", "End date must be after Start date");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(package);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PackageExists(package.PackageId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(package);
        }

        //Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (!IsAdmin())
                return RedirectToAction("index", "Home");
            if (id == null)
                return NotFound();

            var package = await _context.Packages
                .FirstOrDefaultAsync(m => m.PackageId == id);
            if (package == null)
                return NotFound();
            return View(package);
        }

        // Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToAction("index", "Home");
            var package = await _context.Packages
                //.Include(p => p.PackagesProductsSuppliers)
                .FirstOrDefaultAsync(p => p.PackageId == id);
            if (id != package.PackageId)
                return NotFound();

            var relatedBookins = await _context.Bookings
                .Where(b => b.PackageId == id)
                .ToListAsync();
            if (relatedBookins.Any())
                _context.Bookings.RemoveRange(relatedBookins);

            //if (package.PackagesProductsSuppliers != null
            //    && package.PackagesProductsSuppliers.Any())
            //    _context.PackagesProductsSuppliers.RemoveRange(package.PackagesProductsSuppliers);

            _context.Packages.Remove(package);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            
        }

        private bool PackageExists(int? id)
        {
            return _context.Packages.Any(p => p.PackageId == id);
        }
    }
}
