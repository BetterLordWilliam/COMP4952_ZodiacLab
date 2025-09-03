using System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ZodiacApp.Models;

public class ZodiacSubmission
{
    [BindProperty]
    public int Year { get; set; }
}
