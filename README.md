\# DESKTOP ERP PRACTICAL TASK – WPF ERP SYSTEM



\## 📌 Project Overview



This project is a Desktop ERP Application developed as part of a 2-day practical task.  

The objective is to build an installation-based ERP system covering core business operations such as:



\- Accounting  

\- Billing  

\- Inventory  

\- GST Management  



The application is built using modern .NET technologies with proper ERP logic and database safety.



---



\## 🛠 Technology Stack



\- \*\*Framework:\*\* .NET 8  

\- \*\*Application Type:\*\* WPF Desktop Application  

\- \*\*Language:\*\* C#  

\- \*\*Database:\*\* SQL Server Express / LocalDB  

\- \*\*ORM:\*\* Entity Framework Core (Database First Approach)  

\- \*\*Architecture:\*\* MVVM Pattern  

\- \*\*UI Framework:\*\* WPF  

\- \*\*Package Management:\*\* NuGet  



---



\## 📦 NuGet Packages Used



The following NuGet packages are installed and used in the project:



\- Microsoft.EntityFrameworkCore  

\- Microsoft.EntityFrameworkCore.Tools  

\- Microsoft.EntityFrameworkCore.Design  

\- Microsoft.EntityFrameworkCore.SqlServer  

\- MVVM Toolkit (or MVVM Light as per implementation)



---



\## 📂 Implemented Modules



The system includes the following functional modules:



1\. \*\*Company \& Branch Management\*\*  

&nbsp;  - Create and manage multiple companies and branches  



2\. \*\*Party Master (Customer / Supplier)\*\*  

&nbsp;  - Add, update, and manage parties  



3\. \*\*Item \& Inventory Management\*\*  

&nbsp;  - Item creation with GST details  

&nbsp;  - Stock tracking  



4\. \*\*Sales Billing with GST\*\*  

&nbsp;  - GST calculation per item  

&nbsp;  - Invoice generation  



5\. \*\*Accounting \& Ledger System\*\*  

&nbsp;  - Automatic ledger posting for every transaction  



6\. \*\*Payment \& Outstanding Management\*\*  

&nbsp;  - Track payments and dues  



7\. \*\*Cancel Bill Functionality\*\*  

&nbsp;  - Bills can be canceled (No Hard Delete Allowed)



8\. \*\*Reports Module\*\*

&nbsp;  - Sales Reports  

&nbsp;  - GST Reports  

&nbsp;  - Outstanding Reports  



---



\## ⚙ Development Approach



\- \*\*Database First Approach\*\* is used with Entity Framework Core  

\- Models and DbContext are generated from existing database  

\- All business logic follows ERP accounting standards  

\- MVVM pattern is strictly followed for UI and logic separation  



---



\## 🔐 Key Business Rules Followed



\- ❌ No hard delete of financial data  

\- ✔ Ledger posting is mandatory for all transactions  

\- ✔ Proper DB transactions used to maintain data integrity  

\- ✔ GST applied per item  

\- ✔ Inventory is automatically updated on billing  

\- ✔ Cancel Bill feature implemented instead of delete  



---



\## 🗄 Database Safety \& Transactions



\- All billing and accounting operations use \*\*EF Core Transactions\*\*  

\- Data integrity is maintained using relational constraints  

\- Proper validations applied before saving records  

\- Rollback mechanism implemented in case of failure  



---



\## 🧩 Architecture



The project follows clean separation using MVVM:



\- \*\*Models:\*\* Database entities generated via EF Core  

\- \*\*ViewModels:\*\* Business logic and data binding  

\- \*\*Views:\*\* WPF UI screens  

\- \*\*Data Access Layer:\*\* EF Core DbContext  

\- \*\*Services:\*\* For business operations and transactions  



---



\## 🚀 How to Run the Project



\### Prerequisites



\- Visual Studio 2022  

\- .NET 8 SDK  

\- SQL Server Express / LocalDB  



\### Steps to Run



1\. Clone the repository:





