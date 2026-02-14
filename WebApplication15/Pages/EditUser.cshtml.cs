using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace WebApplication15.Pages
{
    public class EditUserModel : PageModel
    {
        private readonly IUserRepository _repository;

        public EditUserModel(IUserRepository repository)
        {
            _repository = repository;
        }

        [BindProperty]
        public UserInput EditedUser { get; set; } = new();

        public string? ErrorMessage { get; set; }

        public IActionResult OnGet(int? id)
        {
            if (id == null || id <= 0)
            {
                ErrorMessage = "Неверный ID пользователя";
                return Page();
            }

            var user = _repository.GetById(id.Value);
            if (user == null)
            {
                ErrorMessage = $"Пользователь с ID {id} не найден";
                return Page();
            }

            EditedUser = new UserInput
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = _repository.GetById(EditedUser.Id);
            if (user == null)
            {
                TempData["Error"] = $"Пользователь с ID {EditedUser.Id} не найден";
                return RedirectToPage("Users");
            }

            user.Name = EditedUser.Name;
            user.Email = EditedUser.Email;
            _repository.Update(user);

            TempData["Message"] = "Пользователь обновлен";
            return RedirectToPage("Users");
        }

        public class UserInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Имя обязательно")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email обязателен")]
            [EmailAddress(ErrorMessage = "Неверный формат email")]
            public string Email { get; set; } = string.Empty;
        }
    }
}
