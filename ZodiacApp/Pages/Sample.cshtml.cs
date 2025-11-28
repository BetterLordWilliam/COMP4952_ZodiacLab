using System;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ZodiacApp.Pages;

public class SampleModel : PageModel
{
    private ILogger<SampleModel> _logger;

    public SampleModel(ILogger<SampleModel> logger)
    {
        _logger = logger;
    }

    public void OnGet()
    {
    }
}
