// Import React hooks: useState for component state, useEffect for side effects (like fetching data)
import { useState, useEffect } from 'react';

/**
 * BowlersTable component - Displays bowler data in a table.
 * Fetches data from the ASP.NET API and shows: Name, Team, Address, City, State, Zip, Phone.
 */
function BowlersTable() {
  // State to hold the list of bowlers from the API (starts empty)
  const [bowlers, setBowlers] = useState([]);
  // Tracks whether we're still waiting for the API response (starts true)
  const [loading, setLoading] = useState(true);
  // Holds any error message if the fetch fails
  const [error, setError] = useState(null);

  // useEffect runs after the component first renders; empty [] means it runs only once on mount
  useEffect(() => {
    // Vite proxy forwards /api to the backend at localhost:5129
    const apiUrl = '/api/bowlers';
    // Flag to avoid updating state if the user navigates away before the fetch completes
    let cancelled = false;

    // Inner function that fetches with retry logic (default 5 attempts)
    const fetchWithRetry = (retries = 5) => {
      // fetch() returns a Promise; sends GET request to the API
      fetch(apiUrl)
        .then((res) => {
          // res.ok is false for 4xx/5xx status codes
          if (!res.ok) throw new Error('Failed to fetch bowlers');
          // Parse the response body as JSON, returns another Promise
          return res.json();
        })
        .then((data) => {
          // Only update state if the component is still mounted (not unmounted)
          if (!cancelled) {
            setBowlers(data);      // Store the array of bowler objects
            setError(null);        // Clear any previous error
            setLoading(false);     // We're done loading
          }
        })
        .catch((err) => {
          // Retry logic: wait 2 seconds, then try again with one fewer retry
          if (!cancelled && retries > 0) {
            setTimeout(() => fetchWithRetry(retries - 1), 2000);
          } else if (!cancelled) {
            setError(err.message);
            setBowlers([]);
            setLoading(false);
          }
        });
    };

    // Kick off the first fetch attempt
    fetchWithRetry();
    // Cleanup function: React calls this when the component unmounts
    return () => { cancelled = true; };
  }, []);

  // Early returns: show different UI based on current state
  if (loading) return <p className="loading">Loading bowlers...</p>;
  if (error) return <p className="error">Error: {error}. Make sure the API is running.</p>;
  if (bowlers.length === 0) return <p>No bowlers found.</p>;

  // Main render: table with bowler data
  return (
    // Wrapper div allows horizontal scroll on small screens (overflow-x in CSS)
    <div className="bowlers-table-container">
      <table className="bowlers-table">
        <thead>
          <tr>
            <th>Bowler Name</th>
            <th>Team Name</th>
            <th>Address</th>
            <th>City</th>
            <th>State</th>
            <th>Zip</th>
            <th>Phone Number</th>
          </tr>
        </thead>
        <tbody>
          {/* map() loops over bowlers array; each bowler becomes one table row */}
          {bowlers.map((bowler, index) => (
            // key helps React track which row changed when re-rendering
            <tr key={index}>
              {/* API returns camelCase: bowlerName, teamName, etc. */}
              <td>{bowler.bowlerName}</td>
              <td>{bowler.teamName}</td>
              <td>{bowler.address}</td>
              <td>{bowler.city}</td>
              <td>{bowler.state}</td>
              <td>{bowler.zip}</td>
              <td>{bowler.phoneNumber}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export default BowlersTable;
