using InsuranceQuote.Data;
using InsuranceQuote.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InsuranceQuote.Controllers;

public class InsureeController(InsuranceContext context) : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Insuree insuree)
    {
        if (!ModelState.IsValid)
        {
            return View(insuree);
        }

        insuree.Quote = CalculateQuote(insuree);
        context.Insurees.Add(insuree);
        await context.SaveChangesAsync();

        return RedirectToAction(nameof(Admin));
    }

    [HttpGet]
    public async Task<IActionResult> Admin()
    {
        var insurees = await context.Insurees
            .OrderByDescending(i => i.Id)
            .ToListAsync();

        return View(insurees);
    }

    public static decimal CalculateQuote(Insuree insuree)
    {
        decimal quote = 50m;

        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - insuree.DateOfBirth.Year;
        if (insuree.DateOfBirth > today.AddYears(-age))
        {
            age--;
        }

        if (age <= 18)
        {
            quote += 100m;
        }
        else if (age <= 25)
        {
            quote += 50m;
        }
        else
        {
            quote += 25m;
        }

        if (insuree.CarYear < 2000)
        {
            quote += 25m;
        }

        if (insuree.CarYear > 2015)
        {
            quote += 25m;
        }

        if (string.Equals(insuree.CarMake, "Porsche", StringComparison.OrdinalIgnoreCase))
        {
            quote += 25m;

            if (string.Equals(insuree.CarModel, "911 Carrera", StringComparison.OrdinalIgnoreCase))
            {
                quote += 25m;
            }
        }

        quote += insuree.SpeedingTickets * 10m;

        if (insuree.HasDui)
        {
            quote *= 1.25m;
        }

        if (insuree.IsFullCoverage)
        {
            quote *= 1.50m;
        }

        return quote;
    }
}
