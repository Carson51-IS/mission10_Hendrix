using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BowlingLeagueAPI.Data;
using BowlingLeagueAPI.Models;

namespace BowlingLeagueAPI.Controllers;

/// <summary>
/// API controller for bowler data. Serves the React front end.
/// NOTE: Only returns bowlers on Marlins or Sharks teams per assignment requirements.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BowlersController : ControllerBase
{
    private readonly BowlingLeagueContext _context;

    public BowlersController(BowlingLeagueContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET api/bowlers - Returns bowlers from Marlins and Sharks teams only.
    /// Includes: Bowler Name (First, Middle, Last), Team Name, Address, City, State, Zip, Phone Number.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BowlerDto>>> GetBowlers()
    {
        // Fetch first, then project in memory - SQLite doesn't support APPLY for string.Join in Select
        var bowlers = await _context.Bowlers
            .Include(b => b.Team)  // Load Team for TeamName
            .Where(b => b.Team!.TeamName == "Marlins" || b.Team!.TeamName == "Sharks")  // Filter per assignment
            .OrderBy(b => b.BowlerLastName)
            .ThenBy(b => b.BowlerFirstName)
            .ToListAsync();

        // Map to DTO with combined Bowler Name (First, Middle, Last)
        var result = bowlers.Select(b => new BowlerDto
        {
            BowlerName = string.Join(" ", new[] { b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName }.Where(s => !string.IsNullOrEmpty(s))),
            TeamName = b.Team!.TeamName,
            Address = b.BowlerAddress,
            City = b.BowlerCity,
            State = b.BowlerState,
            Zip = b.BowlerZip,
            PhoneNumber = b.BowlerPhoneNumber ?? ""
        }).ToList();

        return result;
    }
}
