// Import the Heading and BowlersTable components
import Heading from './components/Heading';
import BowlersTable from './components/BowlersTable';
import './App.css';

/**
 * App - Root component that composes the Bowling League page.
 * Uses Heading (page description) and BowlersTable (bowler data) per assignment requirements.
 */
function App() {
  return (
    <div className="app">
      <Heading />
      <BowlersTable />
    </div>
  );
}

export default App;
