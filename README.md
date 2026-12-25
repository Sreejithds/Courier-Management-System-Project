# Courier Management System

A courier management web application built with ASP.NET Core MVC, Dapper and SQL Server.

## Features
- Admin creates and manages Branch Manager and Delivery Agent accounts (no public sign-up)
- Role-based login and access for Admin, Branch Manager and Delivery Agent
- Parcel booking and agent assignment
- Parcel tracking with event history
- Proof of delivery
- Authentication, authorization and session management

## User Roles
- **Admin:** adds branch managers and delivery agents, and oversees all parcels.
- **Branch Manager:** manages parcels for their branch and assigns delivery agents.
- **Delivery Agent:** sees assigned parcels, updates delivery status and records proof of delivery.

## Tech Stack
- C#, ASP.NET Core MVC
- Dapper
- SQL Server
- HTML, CSS, Bootstrap, JavaScript

## How to Run
1. Install Visual Studio and SQL Server Express.
2. Open the solution in Visual Studio.
3. Update the connection string in `appsettings.json` if your server name is different.
4. Run the project.

## Demo Login
Use these demo accounts to try each role (local test data only):

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@gmail.com | admin123 |
| Branch Manager | kozhikode.manager@gmail.com | 123456 |
| Delivery Agent | kozhikode.agent2@gmail.com | 12345 |

## Author
Sreejith S
