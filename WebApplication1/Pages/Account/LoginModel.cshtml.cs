using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace YourProjectName.Pages.Account // ? SUBSTITUA pelo nome do SEU projeto
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "O email é obrigatório")]
            [EmailAddress(ErrorMessage = "Email inválido")]
            public string Email { get; set; }

            [Required(ErrorMessage = "A senha é obrigatória")]
            [DataType(DataType.Password)]
            public string Password { get; set; }
        }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Aqui você faz a lógica de autenticação
            if (Input.Email == "teste@teste.com" && Input.Password == "123")
            {
                TempData["Success"] = "Login realizado com sucesso!";
                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(string.Empty, "Email ou senha inválidos");
            return Page();
        }
    }
}