namespace BowlingLeagueAPI.Models;

/// <summary>
/// Entity model for the Bowlers table in the Bowling League database.
/// </summary>
public class Bowler
{
    public int BowlerID { get; set; }
    public string BowlerLastName { get; set; } = string.Empty;
    public string BowlerFirstName { get; set; } = string.Empty;
    public string? BowlerMiddleInit { get; set; }
    public string BowlerAddress { get; set; } = string.Empty;
    public string BowlerCity { get; set; } = string.Empty;
    public string BowlerState { get; set; } = string.Empty;
    public string BowlerZip { get; set; } = string.Empty;
    public string? BowlerPhoneNumber { get; set; }
    public int TeamID { get; set; }

    // Navigation property for Team
    public Team? Team { get; set; }
}
