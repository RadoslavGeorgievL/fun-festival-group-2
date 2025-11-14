using Classes;
using DataAccessLayer;
using DTOModels;
using FunFestival_Desktop_App;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunFestival_Web_App.Pages
{
    public class RegistrationModel : PageModel
    {
        public RegistrationDTO regDTO { get; set; }
        private UserManager userManager;

        public RegistrationModel()
        {
            regDTO = new RegistrationDTO();
            userManager = new UserManager(new DBUser());
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if(ModelState.IsValid)
            {
                userManager = new UserManager(new DBUser());

                try
                {
                    User user = new User
                    {
                        Userid = Guid.NewGuid(),
                        FirstName = regDTO.FirstName,
                        LastName = regDTO.LastName,
                        Email = regDTO.Email,
                        PhoneNumber = regDTO.PhoneNumber,
                        Address = new Address
                        {
                            StreetName = regDTO.StreetName,
                            StreetNumber = regDTO.StreetNumber,
                            City = regDTO.City,
                            PostalCode = regDTO.PostCode,
                            Country = regDTO.Country
                        },
                        DateOfBirth = regDTO.DateOfBirth,
                        Gender = regDTO.Gender,
                        Role = "User"
                    };


                    userManager.CreateUser(user, regDTO.Password);

                    ViewData["Success"] = "Registration successful!";
                    return Page();
                }
                catch(Exception ex)
                {
                    ViewData["Error"] = ex.Message;
                    return Page();
                }
            }
            else
            {
                ViewData["Error"] = "Please fill in all the necessary fields!";
                return Page();
            }
        }
    }
}
