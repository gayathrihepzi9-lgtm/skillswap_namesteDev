# Local Testing Steps

## Backend
1. Open a terminal in the backend project folder.
2. Run:
   dotnet run
3. Open the Swagger URL shown in the terminal.
4. Test the user endpoints.

## Frontend
1. Open a terminal in the frontend project folder.
2. Run:
   npm install
   npm run dev
3. Open the local Vite URL in the browser.
4. Test the profile page.

## Expected behavior
- Creating a user should return a success response.
- The frontend should display a success message after submission.
- Data should be stored in the configured local database.
