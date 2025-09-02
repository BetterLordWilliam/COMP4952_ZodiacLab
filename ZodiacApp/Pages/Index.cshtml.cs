using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZodiacApp.Models;

namespace ZodiacApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        ViewData["queen"] = "Queen Elizabeth";
    }

    public void OnPost()
    {
        int iyear = Convert.ToInt32(Request.Form["iyear"]);
        Zodiac zod = Utils.GetZodiac(iyear);
        ViewData["zod"] = zod.ToString();
    }
}
