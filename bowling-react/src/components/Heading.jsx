/**
 * Heading component - Describes what the page is about.
 * Displays the title and description for the Bowling League bowlers page.
 * Required by assignment: "Create a heading component for the web app that describes what the page is about."
 */
function Heading() {
  return (
    <header className="page-heading">
      <h1>Bowling League - Marlins & Sharks</h1>
      <p>
        This page displays information about bowlers on the Marlins and Sharks teams
        from the Bowling League database.
      </p>
    </header>
  );
}

export default Heading;
