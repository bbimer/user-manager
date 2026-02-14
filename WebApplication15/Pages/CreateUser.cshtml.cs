using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebApplication15.Pages
{
    public class CreateUserModel : PageModel
    {
        private readonly IUserRepository _repository;

        public CreateUserModel(IUserRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public UserInput NewUser { get; set; } = new();

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = new User
            {
                Name = NewUser.Name,
                Email = NewUser.Email
            };

            _repository.Add(user);
            TempData["Message"] = "Пользователь добавлен";
            return RedirectToPage("Users");
        }

        public class UserInput
        {
            [Required(ErrorMessage = "Имя обязательно")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email обязателен")]
            [EmailAddress(ErrorMessage = "Неверный формат email")]
            public string Email { get; set; } = string.Empty;
        }
    }
}
