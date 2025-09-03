using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZodiacApp.Models;

namespace ZodiacApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    public bool Sub = false;
    public Zodiac? Result { get; set; }

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
        ViewData["queen"] = "Queen Elizabeth";
    }

    public void OnPost(ZodiacSubmission zs)
    {
        try
        {
            _logger.LogInformation(zs.Year.ToString());
            Zodiac zod = Utils.GetZodiac(zs.Year);
            _logger.LogInformation(zod.ToString());
            Result = zod;
        }
        catch (Exception e)
        {
            _logger.LogInformation(e.Message);
            Result = null;
        }
        finally
        {
            Sub = true;
        }
    }
}
