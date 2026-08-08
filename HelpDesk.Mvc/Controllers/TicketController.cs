using Microsoft.AspNetCore.Mvc;
using HelpDesk.Api.Models;
using HelpDesk.Mvc.Services;

namespace HelpDesk.Mvc.Controllers
{
    public class TicketController : Controller
    {
        private readonly TicketService _ticketService;

        public TicketController(TicketService ticketService)
        {
            _ticketService = ticketService;
        }

        // GET: Ticket/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var tickets = await _ticketService.GetAllTicketsAsync();
            ViewBag.TotalTickets = tickets.Count;
            ViewBag.OpenTickets = tickets.Count(t => string.Equals(t.Status, "Open", StringComparison.OrdinalIgnoreCase));
            ViewBag.ClosedTickets = tickets.Count(t => string.Equals(t.Status, "Closed", StringComparison.OrdinalIgnoreCase));
            return View();
        }

        // GET: Ticket (View All Tickets)
        public async Task<IActionResult> Index()
        {
            var tickets = await _ticketService.GetAllTicketsAsync();
            return View(tickets);
        }

        // GET: Ticket/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // GET: Ticket/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Ticket/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Ticket ticket)
        {
            // Status is automatically hardcoded to Open
            ticket.Status = "Open";
            if (ticket.CreatedDate == default)
            {
                ticket.CreatedDate = DateTime.Now;
            }

            var success = await _ticketService.CreateTicketAsync(ticket);
            if (success)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // GET: Ticket/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // POST: Ticket/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Ticket ticket)
        {
            if (id != ticket.Id)
            {
                return BadRequest();
            }

            var success = await _ticketService.UpdateTicketAsync(id, ticket);
            if (success)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // GET: Ticket/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                return NotFound();
            }
            return View(ticket);
        }

        // POST: Ticket/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _ticketService.DeleteTicketAsync(id);
            return RedirectToAction(nameof(Index));
        }

        // GET: Ticket/Filter?status=Open
        public async Task<IActionResult> Filter(string? status)
        {
            ViewBag.SelectedStatus = status;
            List<Ticket> tickets;
            if (string.IsNullOrEmpty(status))
            {
                tickets = await _ticketService.GetAllTicketsAsync();
            }
            else
            {
                tickets = await _ticketService.GetTicketsByStatusAsync(status);
            }
            return View(tickets);
        }
    }
}
