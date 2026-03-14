# Bowling League - Mission 10 Assignment

A full-stack web app displaying bowler information from the Bowling League database. Built with **ASP.NET Core Web API** (backend) and **React** (frontend).

## Project Structure

```
mission 10 assignment/
├── BowlingLeague.sqlite      # Database (Marlins & Sharks teams)
├── BowlingLeagueAPI/         # ASP.NET Web API
│   ├── Controllers/          # API endpoints
│   ├── Data/                 # DbContext
│   └── Models/               # Entity & DTO classes
└── bowling-react/            # React app (Vite)
    └── src/
        ├── components/       # Heading, BowlersTable
        └── App.jsx
```

## How to Run

From the `mission 10 assignment` folder, run:

```powershell
npm run go
```

That installs dependencies (if needed) and starts both the API (http://localhost:5129) and React (http://localhost:5173). Press **Ctrl+C** to stop both.

---

## Learning Guide: How It All Works

### Database Schema (What You Need to Know)

| Table   | Key Columns |
|---------|-------------|
| **Bowlers** | BowlerID, BowlerFirstName, BowlerMiddleInit, BowlerLastName, BowlerAddress, BowlerCity, BowlerState, BowlerZip, BowlerPhoneNumber, **TeamID** |
| **Teams**   | TeamID, TeamName |

- Bowlers link to Teams via `TeamID`
- Marlins = TeamID 1, Sharks = TeamID 2

### ASP.NET API - Key Concepts

1. **DbContext** (`Data/BowlingLeagueContext.cs`)
   - Connects to SQLite using the connection string in `appsettings.json`
   - Defines `Bowlers` and `Teams` as DbSets

2. **Controller** (`Controllers/BowlersController.cs`)
   - `GET /api/bowlers` returns bowlers from Marlins & Sharks only
   - Uses `.Include(b => b.Team)` to load the Team for each Bowler
   - Uses `.Where()` to filter by team name
   - Maps to `BowlerDto` for a clean API response

3. **CORS** (`Program.cs`)
   - Allows the React app (localhost:5173) to call the API
   - Without CORS, the browser would block cross-origin requests

### React - Key Concepts

1. **Heading.jsx**
   - Simple presentational component
   - No props, no state—just displays the page title and description

2. **BowlersTable.jsx**
   - Uses `useState` for `bowlers`, `loading`, `error`
   - Uses `useEffect` to fetch from `/api/bowlers` when the component mounts
   - Vite proxy forwards `/api/*` to `http://localhost:5129`

3. **App.jsx**
   - Composes `Heading` and `BowlersTable`
   - This is the pattern: break the UI into components, then use them in App

### Submission (Learning Suite)

**Submit your PUBLIC GitHub link in Learning Suite.**

To create a GitHub repo:
1. Create a new repository on GitHub (make it public)
2. Run `git init` in this folder, then `git add .`, `git commit -m "Initial commit"`
3. Add the remote: `git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git`
4. Push: `git push -u origin main`
5. Copy the repo URL and submit in Learning Suite

### What You Can Practice Next

- **Styling**: Customize `App.css` or add a CSS framework (Bootstrap, Tailwind)
- **Error handling**: Improve the error message when the API is down
- **Loading state**: Add a spinner instead of "Loading bowlers..."

---

## API Response Format

```json
[
  {
    "bowlerName": "Barbara Fournier",
    "teamName": "Marlins",
    "address": "67 Willow Drive",
    "city": "Bothell",
    "state": "WA",
    "zip": "98123",
    "phoneNumber": "(206) 555-9876"
  }
]
```
