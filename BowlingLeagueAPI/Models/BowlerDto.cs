namespace BowlingLeagueAPI.Models;

/// <summary>
/// DTO (Data Transfer Object) for the API response.
/// Combines bowler info with team name for the React front end.
/// Matches assignment requirements: Bowler Name, Team Name, Address, City, State, Zip, Phone Number.
/// </summary>
public class BowlerDto
{
    public string BowlerName { get; set; } = string.Empty;  // First, Middle, Last
    public string TeamName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
}
