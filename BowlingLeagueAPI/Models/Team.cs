namespace BowlingLeagueAPI.Models;

/// <summary>
/// Entity model for the Teams table in the Bowling League database.
/// </summary>
public class Team
{
    public int TeamID { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int? CaptainID { get; set; }
}
