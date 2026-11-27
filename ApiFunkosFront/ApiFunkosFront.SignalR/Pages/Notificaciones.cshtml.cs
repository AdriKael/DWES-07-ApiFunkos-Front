using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ApiFunkosFront.SignalR.Pages;

[Authorize(Roles = "Administrador,Usuario")]
public class NotificacionesModel : PageModel {
    public void OnGet() {
    }
}
