using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ZodiacApp.Models;

namespace ZodiacApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    public bool Sub = false;
    public string EMessage { get; set; } = "";
    public Zodiac? Result { get; set; }

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
    }

    public void OnPostFormSubmit(ZodiacSubmission zs)
    {
        try
        {
            // Return the zodiac object for the given year
            _logger.LogInformation(zs.Year.ToString());
            Zodiac zod = Utils.GetZodiac(zs.Year);
            _logger.LogInformation(zod.ToString());
            Result = zod;
        }
        catch (Exception e)
        {
            // Given year is invalid
            _logger.LogInformation(e.Message);
            Result = null;
            EMessage = e.Message;
        }
        finally
        {
            // Record that a submission was made
            Sub = true;
            Page();
        }
    }

    public void OnPostFormReset()
    {
        // Reset form data
        Result = null;
        EMessage = "";
        Sub = false;

        Page();
    }
}
