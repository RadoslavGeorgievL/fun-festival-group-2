using Classes;
using DataAccessLayer;
using FunFestival_Desktop_App;
using ManagerClasses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace FunFestival_Web_App.Pages
{
    [Authorize]
    public class PersonalDetailsModel : PageModel
    {
        public User CurrentUser { get; set; }
        public List<Balance> UserBalances { get; set; }
        public List<Ticket> Tickets { get; set; }

        private readonly UserManager _userManager;
        private readonly BalanceManager _balanceManager;
        private readonly TicketManager _ticketManager;

        public PersonalDetailsModel()
        {
            _userManager = new UserManager(new DBUser());
            _balanceManager = new BalanceManager(new DBBalance(new DAL()));
            _ticketManager = new TicketManager();
        }

        public void OnGet()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userIdClaim))
            {
                Guid userId = Guid.Parse(userIdClaim);

                CurrentUser = _userManager.GetUserById(userId);
                UserBalances = _balanceManager.GetBalancesByUser(userId);
                Tickets = _ticketManager.GetTicketsByUserID(userId);
            }
        }

        public IActionResult OnPostAdd()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized();
            }

            Guid userId = Guid.Parse(userIdClaim);

            var newBalance = new Balance
            {
                BalanceId = Guid.NewGuid(),
                UserId = userId,
                Name = "New Balance",
                Amount = 0,
                LastUpdated = DateTime.Now
            };

            bool success = _balanceManager.CreateBalance(newBalance);

            if (!success)
            {
                return BadRequest("Unable to create a new balance.");
            }

            return RedirectToPage();
        }

        public IActionResult OnPostDelete(Guid balanceId)
        {
            if (balanceId == Guid.Empty)
            {
                return BadRequest("Invalid balance ID.");
            }

            _balanceManager.DeleteBalance(balanceId);

            return RedirectToPage();
        }
    }
}