using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelExperts.Repository.Domain;

namespace TravelExperts.Controllers
{
    public class AgentsController : Controller
    {
        private readonly TravelExpertsContext _context;
        public AgentsController(TravelExpertsContext contex)
        {
            _context = contex;
        }
        public async Task<IActionResult> Index()
        {
            var agents = await _context.Agents
                .ToListAsync();
            return View(agents);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();
            var agent = await _context.Agents
                .FirstOrDefaultAsync(m => m.AgentId == id);

            if (agent == null)
                return NotFound();
            return View(agent);
        }

        //Create
        public IActionResult Create()
        {
            string isadmin = HttpContext.Session.GetString("IsAdmin");

            if (isadmin != "true")
                return RedirectToAction(nameof(Index));

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Agents agent)
        {
            if (HttpContext.Session.GetString("IsAdmin") != "true")
                return RedirectToAction(nameof(Index));
            if (!ModelState.IsValid)
            {
                return View(agent);
            }

            _context.Agents.Add(agent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        //Edit
        public async Task<IActionResult> Edit(int? id)
        {
            string isadmin = HttpContext.Session.GetString("IsAdmin");
            if (isadmin != "true")
                return RedirectToAction(nameof(Index));

            if (id == null)
                return NotFound();

            var agent = await _context.Agents.FindAsync(id);
            if (agent == null)
                return NotFound();
            return View(agent);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("AgentId,AgtFirstName,AgtMiddleInitial,AgtLastName,AgtBusPhone,AgtEmail,AgtPosition,AgencyId")]
            Agents agent)
        {
            string isadmin = HttpContext.Session.GetString("IsAdmin");
            if (isadmin != "true")
                return RedirectToAction(nameof(Index));
            if (id != agent.AgentId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var agentId = await _context.Agents.FindAsync(id);
                    if (agentId == null)
                        return NotFound();
                        agentId.AgtFirstName = agent.AgtFirstName;
                        agentId.AgtLastName = agent.AgtLastName;
                        agentId.AgtBusPhone = agent.AgtBusPhone;
                        agentId.AgtEmail = agent.AgtEmail;
                        agentId.AgtPosition = agent.AgtPosition;

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AgentExists(agent.AgentId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(agent);
        }

        private bool AgentExists(int id)
        {
            return _context.Agents.Any(e => e.AgentId == id);
        }

        // Delete
        public async Task<IActionResult> Delete(int? id)
        {
            string isadmin = HttpContext.Session.GetString("IsAdmin");
            if (isadmin != "true")
                return RedirectToAction(nameof(Index));
            if (id == null)
                return NotFound();
            var agent = await _context.Agents
                .FirstOrDefaultAsync(c => c.AgentId == id);
            if (agent == null)
                return NotFound();
            return View(agent);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string isadmin = HttpContext.Session.GetString("IsAdmin");
            if (isadmin != "true")
                return RedirectToAction(nameof(Index));

            var agent = await _context.Agents.FindAsync(id);
            if (agent == null)
                return NotFound();
            var relatedCustomer = await _context.Customers
                .Where(c => c.AgentId == id)
                .ToListAsync();
            foreach(var cust in relatedCustomer)
            {
                cust.AgentId = null;
            }
            _context.Agents.Remove(agent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
