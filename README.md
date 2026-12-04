# DS_Team — Cinema Ticket Booking System

A Windows Forms desktop application for browsing movies, selecting seats, and
managing cinema bookings. The project is also a practical demonstration of
using classic data structures in an application workflow.

## Features

- Customer and administrator demo sign-in.
- Movie search by title or genre, with movie details and available showtimes.
- Per-movie seat maps, seat availability checks, and undo for seat selection.
- Booking confirmation with a generated electronic ticket.
- Customer booking history and an administrator overview of movies, bookings,
  ticket sales, and available seats.
- Movie management for administrators.

## Data structures

| Structure | Use |
| --- | --- |
| Binary search tree | Indexes movies by title and returns them in title order. |
| Dictionary | Looks up movies by ID. |
| Two-dimensional array | Tracks the 5 × 8 seat map for each movie. |
| Queue | Processes booking requests in FIFO order. |
| Linked list | Keeps the newest booking at the beginning of booking history. |
| Stack | Supports undoing the most recent seat selection. |

## Run the application

1. Use Windows with Visual Studio and the **.NET Framework 4.8 Developer Pack**.
2. Open `DSA Project.sln`.
3. Build the solution and start the application.

If Windows blocks downloaded `.resx` resources, run `Fix-BuildErrors.bat` from
the repository directory and rebuild the solution.

## Demo accounts

| Role | Username | Password |
| --- | --- | --- |
| Administrator | `admin` | `1234` |
| Customer | `user` | `1234` |

These are public demonstration credentials, not production authentication.
Accounts, movies, bookings, and seat reservations are held in memory and reset
when the application exits.

## Project layout

```text
DSA Project/
├── DataStructures/   # Movie index, seat array, booking queue/history, undo stack
├── Forms/            # WinForms screens and their designer resources
├── Models/           # Movie, customer, seat, showtime, and booking models
└── Services/         # Authentication, movie, seat, booking, and ticket logic
```

The application targets **.NET Framework 4.8** and Windows Forms; building or
running it requires Windows desktop development tooling.
