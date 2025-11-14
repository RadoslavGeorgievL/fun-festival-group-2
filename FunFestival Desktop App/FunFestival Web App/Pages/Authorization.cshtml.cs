using Classes;
using ManagerClasses;
using DTOModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FunFestival_Desktop_App;
using System.Data.SqlClient;
using DataAccessLayer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace FunFestival_Web_App.Pages
{
    public class AuthorizationModel : PageModel
    {
        [BindProperty]
        public AuthorizationDTO authDTO { get; set; }

        private UserManager userManager;

        public AuthorizationModel()
        {
            authDTO = new AuthorizationDTO();
            userManager = new UserManager(new DBUser());
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (ModelState.IsValid)
            {
                userManager = new UserManager(new DBUser());

                try
                {
                    User userLog = userManager.UserLogin(authDTO.Email, authDTO.Password);

                    if (userLog == null)
                    {
                        ViewData["Error"] = "No user with this data was found!";
                        return Page();
                    }
                    else
                    {
                        CookieOptions cOptions = new CookieOptions();
                        cOptions.Expires = DateTime.Now.AddDays(1);

                        List<Claim> claims = new List<Claim>();
                        claims.Add(new Claim(ClaimTypes.Email, userLog.Email));
                        claims.Add(new Claim("guid", userLog.Userid.ToString()));
                        claims.Add(new Claim(ClaimTypes.NameIdentifier, userLog.Userid.ToString()));

                        var claimIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                        HttpContext.SignInAsync(new ClaimsPrincipal(claimIdentity));

                        ViewData["Success"] = "Login success!";
                        return RedirectToPage("/Index");
                    }
                }
                catch (Exception ex)
                {
                    ViewData["Error"] = ex.Message;
                }
            }
            else
            {
                ViewData["Error"] = "Please fill in all the necessary fields!";
            }

            return Page();
        }
    }
}