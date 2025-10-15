# Nombre del Proyecto

> The main of this proyect is to facilitate the data management of the hospital with a clean and intuitive interface.

## 📝 General Description

This is a .Net application that allows the user to manage patients, doctors and appointments. The program is designed for manage all the hospital information, like register users, manage appointments, search doctors for speciality, etc.

## ⚙️ Prerequisites

Before running the project, make sure you have the following installed:

- [.NET SDK x.x.x](https://dotnet.microsoft.com/en-us/download)
- Operating System: Windows / Linux / macOS
- Database:
    - PostgreSQL (specify version)
- Recommended code editor: JetBrains Rider
- Packages:
    - EntityFrameworkCore ()
    - Npgsql
    - EF Design

## 🚀 Installation and Running

Follow these steps to clone and run the project locally:

# 1. Clone the repository
````
git clone https://github.com/BrahianMS/PruebaDesC-
cd PruebaDesc-
````

# 2. Configure environment variables (if applicable)
# Create a .env file at the root of the project with content like:
# Database connection string
DB_CONNECTION_STRING="Host=host;Database=database;Port=5432;Username=postgres;Password=password"

# MailKit SMTP configuration
SMTP_HOST="smtp.gmail.com"
SMTP_PORT=587
SMTP_USERNAME="your-email"
SMTP_PASSWORD="your-password"
SMTP_USE_SSL=true

# 3. Restore dependencies
````
dotnet restore
````

# 4. Apply migrations (if using Entity Framework)
````
dotnet ef database update
````

# 5. Run the application
````
dotnet run
````

# 6. Screenshots

![Captura desde 2025-10-14 21-41-00.png](Docs/ScreenShots/Captura%20desde%202025-10-14%2021-41-00.png)
![Captura desde 2025-10-14 21-41-10.png](Docs/ScreenShots/Captura%20desde%202025-10-14%2021-41-10.png)
![Captura desde 2025-10-14 21-41-17.png](Docs/ScreenShots/Captura%20desde%202025-10-14%2021-41-17.png)