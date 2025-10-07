# 📦 MediaUploadApp API

MediaUploadApp is a modular **ASP.NET Core Web API** that allows users to upload, manage, and authenticate access to media files efficiently.

---

##  Features

* **User Authentication**

  * Secure user registration and login using `PasswordHasher<User>`
  * JWT Access Token & Refresh Token support
* **Media Upload Management**

  * Upload, view, update, and delete media files
  * LINQ-based filtering and pagination
* **Response Wrappers**

  * All endpoints return a standard `ServiceMessageResponse<T>` for consistency
* **Rate Limiting & Throttling**

  * Prevents abuse by limiting requests per minute per client/IP
* **API Caching**

  * Response caching for GET requests
  * Distributed caching with **Redis**
* **Background Job Processing**

  * Asynchronous operations using **Hangfire** (e.g., sending emails, file cleanup)
* **Global Exception Handling**

  * Centralized error responses
* **AutoMapper Integration**

  * Simplified DTO ↔ Entity conversion

---

## 🏗️ Project Structure

```
MediaUploadApp/
│
├── MediaUploadApp.Api/              # Controllers and endpoints
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── MediaController.cs
│   │   └── ...
│   └── Program.cs                   # App entry point
│
├── MediaUploadApp.Services/         # Business logic layer
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   └── IMediaService.cs
│   ├── Repositories/
│   │   ├── AuthService.cs
│   │   └── MediaService.cs
│   └── Helper/
│   |   └── ServiceMessageResponse.cs
|   |
|   └── BackgroundJobs
|       └── EmailJob.cs
│
├── MediaUploadApp.Data/             # Data Access Layer (EF Core)
│   ├── Data/
│   │   └── MediaFileDbContext.cs
│   ├── Models/
│   │   ├── MediaFile.cs
│   │   └── Auth/
│   │       └── User.cs
│   └── Mappings/
│       └── AutoMapperProfile.cs
│
└── README.md                        # You are here 🙂
```

---

## ⚙️ Technologies Used

| Category                 | Technology                            |
| ------------------------ | ------------------------------------- |
| **Framework**            | ASP.NET Core 8 Web API                |
| **Database**             | PostGre Server                  |
| **ORM**                  | Entity Framework Core                 |
| **Caching**              | Redis (Distributed Caching)           |
| **Rate Limiting**        | Built-in ASP.NET Core RateLimiter     |
| **Background Jobs**      | Hangfire                              |
| **Mapping**              | AutoMapper                            |
| **Authentication**       | JWT + ASP.NET Identity PasswordHasher |
| **Serialization**        | System.Text.Json                      |
| **Dependency Injection** | Built-in DI Container                 |

---


## 🔑 Authentication Endpoints

| Method | Endpoint             | Description           |
| ------ | -------------------- | --------------------- |
| `POST` | `/api/auth/register` | Register new user     |
| `POST` | `/api/auth/login`    | Login user            |
|  |       | |

---

## 🖼️ Media Endpoints

| Method   | Endpoint            | Description         |
| -------- | ------------------- | ------------------- |
| `POST`   | `/api/media/upload` | Upload media file   |
| `GET`    | `/api/media/all`    | Get all media files |
| `GET`    | `/api/media/{id}`   | Get media by ID     |
| `DELETE` | `/api/media/{id}`   | Delete media        |

---


## 🧰 Future Improvements

*  Implement JWT Refresh Token rotation
*  Add file compression for uploads
*  Add email service (SendGrid / SMTP)
*  Add monitoring (Serilog + Application Insights)

---
