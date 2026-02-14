using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication15.Pages
{
    public class UsersModel : PageModel
    {
        private readonly IUserRepository _repository;

        public UsersModel(IUserRepository repository)
        {
            _repository = repository;
        }

        public List<User> Users { get; set; } = new();

        public void OnGet()
        {
            Users = _repository.GetAll();
        }

        public IActionResult OnPostDelete(int id)
        {
            if (id <= 0)
            {
                TempData["Error"] = "Неверный ID пользователя";
                return RedirectToPage();
            }

            var user = _repository.GetById(id);
            if (user == null)
            {
                TempData["Error"] = $"Пользователь с ID {id} не найден";
                return RedirectToPage();
            }

            _repository.Delete(id);
            TempData["Message"] = "Пользователь удален";
            return RedirectToPage();
        }
    }
}
