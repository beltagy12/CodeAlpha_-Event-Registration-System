# Event Registration System (Backend API)

A robust and scalable Web API built with ASP.NET Core, designed to manage events, user registrations, and authentication. This project follows a Three-Tier Architecture to ensure separation of concerns and maintainability.

---

## Features

* Event Management: Create, retrieve, and manage events with capacity tracking.
* User Authentication: Secure registration and login system for users.
* Registration Logic: Handles event bookings, prevents double-booking, and manages event occupancy.
* Auto-Calculated Capacity: Real-time tracking of available spots per event.
* API Documentation: Fully documented using Swagger / OpenAPI.

---

## Architecture (3-Tier)

The project is structured into three logical layers:

1. Presentation Layer (Web API)
   Handles HTTP requests and provides the Swagger UI.

2. Business Logic Layer (BLL)
   Contains the core logic, validation rules, and business workflows.

3. Data Access Layer (DAL)
   Manages communication with the SQL Server database using ADO.NET / Entity Framework.

---

## Tech Stack

* Framework: .NET 8.0 / ASP.NET Core Web API
* Database: Microsoft SQL Server
* Documentation: Swagger UI
* Language: C#

---

## Project Structure

```text
EventRegistrationSystem/
├── WebAPI/            # Controllers and Configurations
├── BLL/               # Business Logic and Services
└── DAL/               # Database Context and Data Repositories
```

---

## API Endpoints

### Events

* GET /api/Events/all
  Retrieve all available events.

* GET /api/Events/{id}
  Get detailed information about a specific event.

---

### Users

* POST /api/Users/register
  Register a new user account.

* POST /api/Users/login
  Authenticate a user.

---

### Registrations

* POST /api/Registrations/register
  Join an event
  Parameters: userId, eventId

* GET /api/Registrations/user/{userId}
  Get all events a specific user joined.

* DELETE /api/Registrations/cancel/{regId}
  Cancel an existing registration.

---

## Setup and Installation

### 1. Database

Execute the provided SQL scripts to create the database:

EventSystemDB

And create all required tables.

---

### 2. Configuration

Update the appsettings.json file with your SQL Server connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=EventSystemDB;Trusted_Connection=True;"
}
```

---

### 3. Run the Project

* Open the solution in Visual Studio
* Press F5
* Swagger UI will open automatically

---

## 👨‍💻 Author

**Ahmed Beltagy**
Software Engineering Student at Tanta University

