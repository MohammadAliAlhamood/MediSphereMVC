# MediSphereMVC

[![.NET 9](https://img.shields.io/badge/.NET-9.0-blueviolet)](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
[![Razor Pages](https://img.shields.io/badge/ASP.NET-Razor%20Pages-blue)](https://learn.microsoft.com/en-us/aspnet/core/razor-pages/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

---

## ?? MediSphereMVC: Smart Medical Facility Management System

**MediSphereMVC** is a comprehensive, production-ready medical facility management system built with ASP.NET Core Razor Pages (.NET 9). It automates medical and administrative workflows, streamlines communication between all parties (admin, doctors, nurses, patients), and leverages AI for a modern, interactive user experience.

---

### ? **Key Features & Strengths**

- **Modern, Scalable Architecture**: Built on Razor Pages & MVC with clear separation of concerns for maintainability and extensibility.
- **Multi-Role Support**:
  - **Admin**: Manage staff, appointments, medications, reports, attendance, schedules, shifts, and more.
  - **Doctor**: Manage patients, medical reports, and prescriptions.
  - **Nurse**: Manage appointments, attendance, and medication distribution.
  - **Patient**: View personal profile, appointments, medical reports, and prescriptions.
- **Role-Based Dashboards**: Dynamic interfaces tailored to each user's permissions.
- **Comprehensive Patient Management**: Add, edit, delete, and view patient details, linked to appointments and medical reports.
- **Advanced Prescription Management**: Link medications to patients and prescriptions with dosage and frequency details.
- **Detailed Medical Reports**: Create, edit, and view medical reports for each patient with historical tracking.
- **Integrated Appointment System**: Schedule, track, and manage appointments and attendance.
- **AI-Powered Chatbot**: Interactive bot answers user queries and guides them through the system.
- **Modern UX/UI**: Responsive design with Bootstrap, instant notifications (Toastr), dynamic tables (DataTables), and modern icons.
- **Automatic Seed Data**: Instantly try the system with pre-populated data (staff, patients, medications, etc.).
- **High Security**: Fine-grained role management using ASP.NET Identity with secure authentication.
- **Customizable & Extensible**: Easily add new features or integrate with other systems.

---

### ??? **Project Structure**
MediSphereMVC/
?
??? Areas/
?   ??? Admin/         # Admin dashboards
?   ??? Doctor/        # Doctor dashboards (patients, reports, prescriptions)
?   ??? Nurses/        # Nurse dashboards
?   ??? Customer/      # Public interface (chatbot)
?
??? DataAccess/
?   ??? Data/          # ApplicationDbContext & seed data
?   ??? Repository/    # Repository layer
?
??? Models/            # All models (patient, doctor, medication, etc.)
??? Views/             # Razor Views
??? wwwroot/           # Styles, JS, images
??? MediSphereMVC.csproj
??? README.md
---

### ?? **Getting Started**

#### 1. **Prerequisites**
- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- SQL Server (or LocalDB)
- Visual Studio 2022 or later (recommended)

#### 2. **Setup Steps**

1. **Clone the repository:**git clone https://github.com/your-username/MediSphereMVC.git
cd MediSphereMVC/MediSphereMVC2. **Configure the database connection** in `appsettings.json`.
3. **Apply migrations and seed data:**dotnet ef database update   > The system will auto-populate with demo data (staff, patients, medications, etc.).
4. **Run the application:**dotnet run   Or use Visual Studio: `F5` or `Ctrl+F5`.

#### 3. **Login**
- Use the default credentials (you can change them in the database or code).

---

### ?? **Usage Examples**

- **Admin Dashboard:** Manage all system entities from a single place.
- **Doctor Dashboard:** View patients, add medical reports, issue prescriptions.
- **Patient Dashboard:** Track appointments, view reports and prescriptions.
- **Chatbot:** Ask about any feature or usage and get instant AI-powered answers.

---

### ?? **Tech Stack**

- ASP.NET Core Razor Pages & MVC
- Entity Framework Core (Code First)
- ASP.NET Identity (multi-role)
- Bootstrap 5, DataTables, Toastr, SweetAlert2
- jQuery, JavaScript
- SQL Server

---

### ?? **Why Choose MediSphereMVC?**

- **Production-Ready**: Robust, scalable, and extensible architecture.
- **Easy Customization**: Add new roles or features with minimal effort.
- **Bilingual UI**: Arabic & English support (easily extendable).
- **Modern UX**: Responsive, user-friendly design.
- **AI Integration**: Built-in chatbot for interactive help.
- **High Security**: Fine-grained role management and user data protection.

---

### ?? **Contributing**

We welcome all contributions!
- Open an Issue for suggestions or bugs.
- Submit a Pull Request for improvements or new features.
- See the contribution guidelines in the repository.

---

### ?? **Contact & Support**

For any questions or technical support, contact: **MohammadAlhamood20031010@gmail.com**

Or open an [issue](https://github.com/your-username/MediSphereMVC/issues).

---

**MediSphereMVC**  
Smart solutions for medical facility management  
*Ready for professional environments!*

---