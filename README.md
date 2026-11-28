# SPMSAPI – Student Project Management API

## Overview

SPMSAPI is an ASP.NET Core Web API for a Student Project Management System. It supports project and task management for three roles: Admin, Faculty, and Student.

**Architecture:** Controllers → Services → Entity Framework Core → SQL Server

The API uses DTOs and generic response classes:
- `ResponseResult<T>`
- `PageResponce<T>`

## Technology Stack

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- Role-Based Authorization
- FluentValidation
- Postman

## Features

- JWT authentication and authorization
- Admin, Faculty, and Student roles
- User and role management
- Project management
- Project allocation management
- Task management
- CRUD operations
- Pagination, filtering, and sorting
- Soft delete and restore
- Role-specific dashboards
- LINQ-based dashboard statistics
- Profile-picture upload and removal
- DTO-based requests and responses
- API versioning

## User Roles and Permissions

### Admin
- Full access to the system.
- Manage users, roles, and user-role assignments.
- Manage statuses and priorities.
- Full access to all projects, allocations, and tasks.
- Access the Admin Dashboard.
- Upload profile pictures for other active users.

### Faculty
- View and manage their own projects.
- Manage their own project allocations.
- Manage tasks belonging to their own allocations.
- Access their own Faculty Dashboard.
- Upload and remove their own profile picture.
- Cannot access administrative modules such as Users, Roles, Statuses, and Priorities.

### Student
- View their own projects.
- View their own project allocations.
- View their own tasks.
- Access their own Student Dashboard.
- Upload and remove their own profile picture.
- Read-only access to project-related information.

**Security:** Authorization is enforced in API controllers, and ownership is checked again in the service layer.

## Dashboard and LINQ Statistics

The Admin Dashboard provides 27 LINQ-based statistics, including:

- Student, faculty, and project counts.
- Status and priority counts.
- Faculty and student summaries.
- Top and bottom performers.
- Overdue and follow-up tasks.
- Student grades.
- Monthly completion statistics.
- Role statistics.
- Project score and progress statistics.
- Faculty rankings.
- Project task statistics.

Faculty and Student dashboards show statistics according to their permissions.

### Student Grading

| Percentage | Grade |
|---|---|
| 90 and above | A |
| 80–89 | B |
| 70–79 | C |
| 60–69 | D |
| Below 60 | F |

The Task model includes an optional `FollowUpDate` field supported by an Entity Framework Core migration.

## API Versioning

The versioned API base URL is:

`/api/v1`

### Example Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/Auth/login` | User login |
| GET | `/api/v1/Dashboard/admin` | Admin dashboard |
| GET | `/api/v1/Dashboard/faculty` | Faculty dashboard |
| GET | `/api/v1/Dashboard/student` | Student dashboard |
| GET | `/api/v1/Project` | Get projects |
| GET | `/api/v1/Task` | Get tasks |
| POST | `/api/v1/Profile/me/picture` | Upload profile picture |

The previous unversioned `/api/...` routes are also retained for backward compatibility. New integrations should use `/api/v1/...` where available.

## Profile Picture Management

All authenticated roles can upload a profile picture for their own account. Admin can also upload a picture for another active user.

### Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/v1/Profile/me/picture` | Upload own picture |
| POST | `/api/v1/Profile/{userId}/picture` | Upload picture by user ID |
| GET | `/api/v1/Profile/me` | Get own profile |
| DELETE | `/api/v1/Profile/me/picture` | Remove own picture |

### Upload Requirements

- Request type: `multipart/form-data`
- Field name: `file`
- Supported formats: JPG, JPEG, PNG, WEBP, GIF
- Maximum file size: 5 MB

Uploaded files are stored under:

`wwwroot/uploads/profile`

## Installation and Setup

### Prerequisites

- Visual Studio
- Compatible .NET SDK
- SQL Server
- Postman

### Steps

1. Clone or download the repository.
2. Open `SPMSAPI.sln` in Visual Studio.
3. Open `appsettings.json`.
4. Configure the SQL Server connection string.
5. Apply the required Entity Framework Core migrations.
6. Run the project using Visual Studio or the command below:

```bash
dotnet run
```

7. Use the HTTPS URL displayed by the application.

## Development Seed Accounts

| Role | Email | Password |
|---|---|---|
| Admin | `admin@spms.local` | `Admin@123` |
| Faculty | `faculty1@spms.local` | `Faculty@123` |
| Student | `student1@spms.local` | `Student@123` |

**Note:** These are development credentials. Do not use them in production.

## Postman API Testing

The project includes **one combined Postman collection** containing role-based APIs and profile APIs.

**Collection filename:**

`SPMSAPI_Role_Based_and_Profile_APIs.postman_collection.json`

### Collection Details

- 77 API requests
- 15 top-level folders
- 9 collection variables
- Admin, Faculty, and Student API requests
- Profile-picture upload, retrieval, and removal requests
- Versioned and existing API routes

### Collection Variables

| Variable | Purpose |
|---|---|
| `baseUrl` | API base URL |
| `adminToken` | Admin JWT token |
| `facultyToken` | Faculty JWT token |
| `studentToken` | Student JWT token |
| `profileImageFile` | Local image file path |
| `adminUserId` | Admin user ID |
| `facultyUserId` | Faculty user ID |
| `studentUserId` | Student user ID |
| `profileImagePath` | Uploaded image path |

### How to Test

1. Start the SPMSAPI backend.
2. Open Postman.
3. Import `SPMSAPI_Role_Based_and_Profile_APIs.postman_collection.json`.
4. Set the `baseUrl` variable to your running API URL.
5. Run the Admin, Faculty, and Student login requests.
6. Set the returned JWT tokens in the corresponding collection variables if they are not populated automatically.
7. Execute the API requests according to the required role.
8. For profile-picture upload, set `profileImageFile` to an actual image path on your computer.

The profile-picture upload request uses `multipart/form-data` with the field name `file`.

## Important Notes

- Configure the database connection string before running the API.
- Use the correct API base URL in Postman.
- Use valid JWT tokens for authenticated requests.
- Backend authorization prevents unauthorized access.
- Do not publish production credentials or private tokens.

## Conclusion

The Student Project Management System provides a secure and structured API for managing academic projects, faculty allocations, student tasks, and user access. It combines role-based authorization, dashboard analytics, profile management, and versioned APIs to support Admin, Faculty, and Student operations.