using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FunkoApp.RazorPages.Pages;

[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
[IgnoreAntiforgeryToken]
<<<<<<< HEAD
public class ErrorModel : PageModel {
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet() {
=======
public class ErrorModel : PageModel
{
    public string? RequestId
    {
        get; set;
    }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);

    public void OnGet()
    {
>>>>>>> dev
        RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
    }
}