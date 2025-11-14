using Microsoft.AspNetCore.Authorization;
using DTOModels;
using Classes;
using ManagerClasses;
using Interfaces;
using DataAccessLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System.Text.Json;
using Newtonsoft.Json;
using Managers;
using Classes.location;

namespace FunFestival_Web_App.Pages
{
    public class TicketInfoModel : PageModel
    {
        private readonly DBFestival _festivalService = new DBFestival();
        private readonly DBUser _userService = new DBUser();
        private readonly IDBTicket _ticketService;
        private readonly EmailManager emailManager = new EmailManager("mailrelay.fhict.local", 25, "Fun Festival Co.", "i529670@student.fontys.nl");
        private readonly TicketManager _ticketManager = new TicketManager();
        private readonly DBLocationSpace _locationService = new DBLocationSpace();
        private readonly PaymentTransactionManager _transactionManager;

        public List<User> Users { get; set; } = new List<User>();
        public List<User> UserGroup { get; set; } = new List<User>();
        public List<Balance> UserBalances { get; set; } = new List<Balance>();

        public List<CampingSpot> CampingSpots { get; set; } = new List<CampingSpot>();

        public List<CampingSpot> rentedCSs { get; set; } = new List<CampingSpot>();

        [BindProperty]
        public TicketDTO ticketDTO { get; set; }

        [BindProperty]
        public Guid UserID { get; set; }

        [BindProperty]
        public Guid SelectedBalanceId { get; set; }

        public TicketInfoModel(DBFestival dbFestival, DBUser dbUser, IDBTicket dbTicket, TicketManager ticketManager, DBLocationSpace locationService)
        {
            ticketDTO = new TicketDTO();
            _festivalService = dbFestival;
            _userService = dbUser;
            _ticketService = dbTicket;
            _ticketManager = ticketManager;
            _transactionManager = new PaymentTransactionManager(new DBPaymentTransaction(new DAL()));
            _locationService = locationService;
            rentedCSs = new List<CampingSpot>();
            CampingSpots = new List<CampingSpot>();
        }

        public void InitializePage(Guid FestivalID)
        {
            var festival = _festivalService.GetFestivalByID(FestivalID);
            ticketDTO.festival = festival;

            var userGroupKey = $"UserGroup_{FestivalID}";
            var usersKey = $"Users_{FestivalID}";
            var totalPriceKey = $"TotalPrice_{FestivalID}";

            var ID = User.FindFirst("guid")?.Value;

            string UserGroupString = HttpContext.Session.GetString(userGroupKey);
            string UsersString = HttpContext.Session.GetString(usersKey);
            string TotalPriceString = HttpContext.Session.GetString(totalPriceKey);

            if (!string.IsNullOrEmpty(UserGroupString))
            {
                UserGroup = JsonConvert.DeserializeObject<List<User>>(UserGroupString);
            }
            if (!string.IsNullOrEmpty(TotalPriceString))
            {
                ticketDTO.totalPrice = JsonConvert.DeserializeObject<double>(TotalPriceString);
            }
            else
            {
                ticketDTO.totalPrice = festival.price;
            }
            if (!string.IsNullOrEmpty(UsersString))
            {
                Users = JsonConvert.DeserializeObject<List<User>>(UsersString);
            }
            else
            {
                Users = _userService.GetAllUsers();
            }
            if (Guid.TryParse(ID, out Guid userID))
            {
                var user = _userService.GetUserById(userID);
                var campingSpots = _locationService.GetCampingSpotsByUserID(userID);
                rentedCSs = campingSpots;
                ticketDTO.Email = user.Email;
                ticketDTO.FirstName = user.FirstName;
                ticketDTO.LastName = user.LastName;
                ticketDTO.PhoneNumber = user.PhoneNumber;

                UserBalances = new BalanceManager(new DBBalance(new DAL())).GetBalancesByUser(userID);
            }

            foreach (Guid i in festival.LocationIDs)
            {
                var campingSpots = _locationService.GetCampingSpotsByLocationID(i);
                CampingSpots = campingSpots;
            }
        }

        public IActionResult OnGet(Guid FestivalID)
        {
            if (FestivalID == Guid.Empty)
            {
                return RedirectToPage("/Index");
            }
            InitializePage(FestivalID);
            var ID = User.FindFirst("guid")?.Value;
            if (ID == null)
            {
                return RedirectToPage("/Authorization");
            }
            return Page();
        }

        public void OnPostCancelRentSpot(int campingSpotId, Guid FestivalID)
        {
            InitializePage(FestivalID);
            var ID = User.FindFirst("guid")?.Value;
            if (Guid.TryParse(ID, out Guid userID))
            {
                _locationService.CancelRentCampingSpot(campingSpotId);
            }
            var c = _locationService.GetCampingSpotByID(campingSpotId);
            ticketDTO.totalPrice -= c.Rent;
        }

        public void OnPostRentSpot(int campingSpotId, Guid FestivalID)
        {
            InitializePage(FestivalID);
            var ID = User.FindFirst("guid")?.Value;
            if (Guid.TryParse(ID, out Guid userID))
            {
                _locationService.RentCampingSpots(campingSpotId, userID);
            }
            foreach (var c in rentedCSs)
            {
                ticketDTO.totalPrice += c.Rent;
            }
        }

        public async Task<IActionResult> OnPostCheckOut(Guid FestivalID)
        {
            InitializePage(FestivalID);
            var ID = User.FindFirst("guid")?.Value;

            if (string.IsNullOrEmpty(ID))
            {
                return RedirectToPage("/Authorization");
            }

            if (SelectedBalanceId == Guid.Empty)
            {
                ModelState.AddModelError("", "Please select a valid balance.");
                return Page();
            }

            var balanceManager = new BalanceManager(new DBBalance(new DAL()));
            var balance = balanceManager.GetBalanceById(SelectedBalanceId);
            if (balance == null || balance.Amount < (decimal)ticketDTO.totalPrice)
            {
                ModelState.AddModelError("", "Insufficient balance.");
                return Page();
            }

            balance.DeductAmount((decimal)ticketDTO.totalPrice);
            balanceManager.UpdateBalance(balance);

            var userId = Guid.Parse(ID);
            var ticket = _ticketManager.CreateSingleTicket();
            _ticketService.CreateTicket(ticket, userId);
            _transactionManager.LogTicketTransaction(ticket, userId, SelectedBalanceId);

            bool emailSent = await emailManager.SendEmailAsync(ticketDTO.Email, "Purchase Confirmation",
                "Thanks for your purchase!\nYou can view the purchased tickets inside the webpage!");

            if (UserGroup.Count > 0)
            {
                foreach (var user in UserGroup)
                {
                    var groupTicket = _ticketManager.CreateSingleTicket();
                    _ticketService.CreateTicket(groupTicket, user.Userid);
                    _transactionManager.LogTicketTransaction(groupTicket, userId, SelectedBalanceId);
                }
            }

            _festivalService.SoldATicket(FestivalID);

            return RedirectToPage("/GalleryPage");
        }
        public IActionResult OnPostRemoveUser(Guid FestivalID)
        {
            InitializePage(FestivalID);
            var userGroupKey = $"UserGroup_{FestivalID}";
            var usersKey = $"Users_{FestivalID}";
            var totalPriceKey = $"TotalPrice_{FestivalID}";
            var user = _userService.GetUserById(UserID);
            UserGroup.RemoveAll(u => u.Userid == user.Userid);
            Users.Add(user);
            if (UserGroup.Count > 3)
            {
                ticketDTO.totalPrice = ticketDTO.festival.groupPrice * (UserGroup.Count + 1);
            }
            else
            {
                ticketDTO.totalPrice = ticketDTO.festival.price * (UserGroup.Count + 1);
            }
            string UserGroupString = JsonConvert.SerializeObject(UserGroup);
            string UsersString = JsonConvert.SerializeObject(Users);
            HttpContext.Session.SetString(userGroupKey, UserGroupString);
            HttpContext.Session.SetString(usersKey, UsersString);
            HttpContext.Session.SetString(totalPriceKey, ticketDTO.totalPrice.ToString());
            if (rentedCSs != null && rentedCSs.Count > 0)
            {
                foreach (var c in rentedCSs)
                {
                    ticketDTO.totalPrice += c.Rent;
                }
            }
            return Page();
        }

        public IActionResult OnPostConfirmUser(Guid FestivalID)
        {
            InitializePage(FestivalID);
            var userGroupKey = $"UserGroup_{FestivalID}";
            var usersKey = $"Users_{FestivalID}";
            var totalPriceKey = $"TotalPrice_{FestivalID}";
            var user = _userService.GetUserById(UserID);
            if (!string.IsNullOrEmpty(user.Email))
            {
                if (user != null && !UserGroup.Contains(user))
                {
                    UserGroup.Add(user);
                    Users.Remove(user);
                    if (UserGroup.Count > 3)
                    {
                        ticketDTO.totalPrice = ticketDTO.festival.groupPrice * (UserGroup.Count + 1);
                    }
                    else
                    {
                        ticketDTO.totalPrice = ticketDTO.festival.price * (UserGroup.Count + 1);
                    }
                    string UserGroupString = JsonConvert.SerializeObject(UserGroup);
                    string UsersString = JsonConvert.SerializeObject(Users);
                    HttpContext.Session.SetString(userGroupKey, UserGroupString);
                    HttpContext.Session.SetString(usersKey, UsersString);
                    HttpContext.Session.SetString(totalPriceKey, ticketDTO.totalPrice.ToString());
                }
            }
            if (rentedCSs != null && rentedCSs.Count > 0)
            {
                foreach (var c in rentedCSs)
                {
                    ticketDTO.totalPrice += c.Rent;
                }
            }

            return Page();
        }
    }
}