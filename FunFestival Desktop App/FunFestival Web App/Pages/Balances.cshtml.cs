using Classes;
using DataAccessLayer;
using ManagerClasses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace FunFestival_Web_App.Pages
{
    public class BalancesModel : PageModel
    {
        private readonly BalanceManager _balanceManager;
        private readonly QRManager _qrManager;

        public Balance Balance { get; private set; }
        public List<Balance> UserBalances { get; private set; }
        public string QRCodeBase64 { get; private set; }

        [BindProperty]
        public decimal Amount { get; set; }

        [BindProperty]
        public string NewName { get; set; }

        public BalancesModel()
        {
            _balanceManager = new BalanceManager(new DBBalance(new DAL()));
            _qrManager = new QRManager();
        }

        public IActionResult OnGet(Guid? id)
        {
            var userId = GetLoggedInUserId();
            if (userId == Guid.Empty)
                return Unauthorized();

            // Load user balances
            UserBalances = _balanceManager.GetBalancesByUser(userId);

            if (id == null && UserBalances.Count > 0)
                id = UserBalances[0].BalanceId;

            if (id == null)
                return RedirectToPage(new { id });

            // Load the selected balance
            Balance = _balanceManager.GetBalanceById(id.Value);

            if (Balance == null || Balance.UserId != userId)
                return NotFound();

            // Generate QR Code for the selected balance
            QRCodeBase64 = _qrManager.GenerateQRCode($"{Balance.BalanceId}");

            return Page();
        }

        public IActionResult OnPostAddFunds(Guid id)
        {
            var userId = GetLoggedInUserId();
            if (userId == Guid.Empty)
                return Unauthorized();

            if (Amount <= 0)
            {
                ModelState.AddModelError("", "Amount must be greater than 0.");
                return RedirectToPage(new { id });
            }

            Balance = _balanceManager.GetBalanceById(id);

            if (Balance == null || Balance.UserId != userId)
                return NotFound();

            if (!_balanceManager.AddToBalance(id, Amount))
            {
                ModelState.AddModelError("", "Unable to add funds to the balance.");
            }

            return RedirectToPage(new { id });
        }

        public IActionResult OnPostRenameBalance(Guid id)
        {
            var userId = GetLoggedInUserId();
            if (userId == Guid.Empty)
                return Unauthorized();

            if (string.IsNullOrWhiteSpace(NewName))
            {
                ModelState.AddModelError("", "Balance name cannot be empty.");
                return RedirectToPage(new { id });
            }

            // Load the balance to validate ownership
            Balance = _balanceManager.GetBalanceById(id);
            if (Balance == null || Balance.UserId != userId)
                return NotFound();

            // Directly update the balance name using the manager class
            _balanceManager.UpdateBalanceName(id, NewName);

            // Reload the updated balance and balances for display
            Balance = _balanceManager.GetBalanceById(id);
            UserBalances = _balanceManager.GetBalancesByUser(userId);

            return RedirectToPage(new { id });
        }

        private Guid GetLoggedInUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return string.IsNullOrEmpty(userIdClaim) ? Guid.Empty : Guid.Parse(userIdClaim);
        }
    }
}