Logistics Intelligence Dashboard

A desktop application built with C# WinForms and MySQL that simulates real-world logistics operations, combining data management, analytics, and visualisation into a single system.

📌 Overview

The Logistics Intelligence Dashboard is designed to manage and analyse logistics data such as vehicles, deliveries, maintenance, and warehouse stock.

This project demonstrates the ability to:

Build full CRUD systems

Design relational databases

Integrate backend with UI

Generate business insights through KPIs and charts

⚙️ Features
🚗 Vehicle Management

Add new vehicles

Update existing vehicle records

Delete vehicles

View all vehicles in a dynamic DataGrid

📊 Dashboard & KPIs

Total number of vehicles

Total deliveries

Total maintenance cost

Low stock alerts

📈 Data Visualisation

Maintenance cost per vehicle (bar chart)

Real-time updates based on database changes

🗄️ Database Integration

MySQL relational database

Foreign key relationships

Structured data modelling

🧰 Technologies Used

C# (.NET WinForms)

MySQL

LiveCharts (WinForms)

ADO.NET (MySql.Data)

🧠 Key Concepts Demonstrated

CRUD operations (Create, Read, Update, Delete)

Relational database design (Primary & Foreign Keys)

Data binding (DataGridView)

Event-driven programming

Separation of concerns (UI ↔ Data Layer)

Data visualisation techniques

<img width="1427" height="612" alt="LogisticsIntelligence dashboard" src="https://github.com/user-attachments/assets/83f851b0-ba53-4fdd-9f81-13ced868cfff" />

How to Run

Clone the repository
git clone https://github.com/YOUR_USERNAME/Logistics-Intelligence-Dashboard.git

Open the solution in Visual Studio

Set up the MySQL database

Create database: logistics_dashboard_db

Run your table scripts

Update connection string in DatabaseHelper.cs

Example:
server=localhost;database=logistics_dashboard_db;uid=root;pwd=YOUR_PASSWORD;

Run the application

📂 Project Structure

LogisticsIntelligenceDashboard/
│
├── Data/
│ └── DatabaseHelper.cs
│
├── MainDashboardForm.cs
├── Program.cs
├── README.md

🎯 Future Improvements

Route optimisation system

Predictive maintenance analytics

Advanced filtering (date, vehicle, depot)

UI/UX improvements

Authentication system

👨‍💻 Author

Ed
Software Engineering Student
Aspiring Software Developer / Data Analyst
