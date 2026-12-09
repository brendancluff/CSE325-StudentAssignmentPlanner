
# Student Assignment Planner

## CSE 325 - .NET Software Development

**Developer:** Brendan Cluff

**Project Type:** Individual Group Project

## Project Overview

The Student Assignment Planner is a web application designed
to help college students organize their courses, manage
assignments, track deadlines, and monitor academic progress.

Each student can create a personal account and manage their
own courses and assignments without accessing another
student's information.

## Project Links

- Live Application:
  https://student-assignment-planner-ak0u.onrender.com

- GitHub Repository:
  https://github.com/brendancluff/CSE325-StudentAssignmentPlanner

## Features

- User registration, login, and logout
- Protected application pages
- Individual student accounts and private data
- Create, view, edit, and delete courses
- Create, view, edit, and delete assignments
- Assignment due dates and descriptions
- Assignment completion tracking
- Course and assignment status filtering
- Overdue assignment identification
- Dashboard statistics
- Assignment completion percentage
- Upcoming deadline tracking
- Input validation
- Duplicate course prevention
- Deletion confirmation prompts
- Error handling and user feedback
- Responsive design
- Accessible form labels and navigation

## Technologies Used

- C#
- .NET 8
- ASP.NET Core
- Blazor Interactive Server
- ASP.NET Core Identity
- Entity Framework Core
- SQLite
- Razor Pages
- Bootstrap
- HTML and CSS
- Docker
- Render
- Git and GitHub
- Trello

## User Guide

### Create an Account

1. Open the live application.
2. Select Register.
3. Enter an email address and password.
4. Complete registration to access the planner.

Passwords must contain at least eight characters,
including an uppercase letter, lowercase letter,
number, and special character.

### Manage Courses

1. Navigate to Courses.
2. Enter a course name.
3. Select Add Course.
4. Use Edit to update an existing course.
5. Use Delete to remove a course.

Courses containing assignments cannot be deleted until
their assignments have been removed.

### Manage Assignments

1. Navigate to Assignments.
2. Enter an assignment title.
3. Enter an optional description.
4. Select a course.
5. Select a due date.
6. Select Add Assignment.

Assignments can be edited, deleted, marked as completed,
or returned to an incomplete status.

Use the course and status filters to locate specific
assignments.

### Dashboard

The dashboard displays:

- Total courses
- Total assignments
- Pending assignments
- Completed assignments
- Overdue assignments
- Completion percentage
- Overall progress
- Upcoming deadlines

### Log Out

Select Logout from the navigation menu and confirm
to securely end your session.

## Installation and Local Development

### Prerequisites

- .NET 8 SDK or a compatible newer SDK
- Git
- Visual Studio Code or Visual Studio

### Clone the Repository

```bash
git clone https://github.com/brendancluff/CSE325-StudentAssignmentPlanner.git
cd CSE325-StudentAssignmentPlanner
```

### Restore Dependencies

```bash
dotnet restore
```

### Build the Application

```bash
dotnet build
```

### Run the Application

```bash
dotnet run
```

Open the localhost address displayed in the terminal.

Database migrations are automatically applied when
the application starts.

## Project Structure

| Directory or File | Purpose |
|---|---|
| Components | Blazor pages, navigation, and layouts |
| Components/Pages | Dashboard, courses, and assignments |
| Data | Entity Framework database context |
| Models | Course and assignment data models |
| Migrations | Database schema and migration history |
| Pages | Registration, login, and logout pages |
| wwwroot | Static assets and styling |
| Program.cs | Application configuration and services |
| Dockerfile | Cloud deployment configuration |
| .dockerignore | Excludes unnecessary deployment files |

## Security

The application uses ASP.NET Core Identity for authentication
and password hashing.

Application pages require authentication. Database queries
are restricted to the authenticated user's records.

Course ownership is verified before assignments are created
or updated. Record ownership is also verified before
modification or deletion.

The deployed application uses HTTPS through Render.

## Error Handling

The application includes:

- Required field validation
- Maximum input length validation
- Duplicate course detection
- Course ownership validation
- Deletion confirmation
- Protection against deleting courses with assignments
- Database exception handling
- Server-side error logging
- User-friendly error messages
- Prevention of repeated submissions

## Testing and Quality Assurance

Manual testing was performed throughout development.

| Test Area | Result |
|---|---|
| Application build | Passed |
| Registration and authentication | Passed |
| Protected application routes | Passed |
| User data isolation | Passed |
| Course CRUD operations | Passed |
| Assignment CRUD operations | Passed |
| Assignment completion tracking | Passed |
| Input validation | Passed |
| Deletion confirmation | Passed |
| Dashboard statistics | Passed |
| Mobile responsiveness | Passed |
| Cloud deployment | Passed |
| Production functionality | Passed |

### Lighthouse Results

The login page was evaluated using Chrome Lighthouse.

| Category | Score |
|---|---:|
| Performance | 96 |
| Accessibility | 100 |
| Best Practices | 96 |
| SEO | 90 |

Accessibility improvements include associated form labels,
semantic headings, accessible progress indicators,
screen reader feedback, and responsive layouts.

Automated accessibility scores do not establish complete
WCAG compliance. Additional accessibility testing is
recommended.

## Deployment

The application is deployed to Render using Docker.

The Docker configuration restores dependencies, builds
the application, and publishes a production release.

Database migrations are automatically applied during
application startup.

Render monitors application availability through the
`/health` endpoint.

GitHub integration supports automatic deployment when
changes are pushed to the main branch.

## Known Limitations

The application currently uses Render's free hosting plan.

- The service may temporarily sleep during inactivity.
- Initial requests may take 50 seconds or longer.
- SQLite data is stored in the container's temporary storage.
- Accounts and assignments may be lost after restarts
  or redeployments.
- Authentication keys are not additionally encrypted at rest.
- Email verification and password recovery are not implemented.

A paid hosting plan with persistent storage and improved
key management is recommended for long-term production use.

## Future Improvements

- Persistent cloud database storage
- Email verification
- Password recovery
- Assignment reminder notifications
- Calendar integration
- Assignment priority levels
- Dark mode
- Automated testing
- Additional accessibility testing

## Project Management

This project was completed individually because I was the
only member of my assigned group.

Trello was used to organize development tasks, track
progress, and manage project milestones.

GitHub was used for version control, development history,
and cloud deployment.

## Conclusion

The Student Assignment Planner provides college students
with a centralized application for managing courses,
assignments, deadlines, and academic progress.

The project demonstrates .NET development, Blazor,
database integration, authentication, CRUD operations,
error handling, responsive design, and cloud deployment.

Developed by Brendan Cluff for CSE 325.
