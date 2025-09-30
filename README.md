# 📊 Blazor CSV → JSON Viewer

A Blazor Server + Minimal API demo that converts CSV data into JSON and displays it in a table.

---

## 🚀 Features

- Convert CSV → JSON with a Minimal API  
- Display JSON data in a Blazor page  
- Simple and clean project structure  
- Easy to extend (uploads, EF Core, filtering, etc.)

---

## 📂 Project Structure

- `Pages/CsvToJson.razor` → Blazor page to render JSON table  
- `Program.cs` → Minimal API + Blazor setup  
- `wwwroot/` → Static files  
- `BlazorCsvJsonDemo.csproj`  

---

## 🛠 Getting Started

### 1. Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)  
- Visual Studio 2022 or VS Code  

### 2. Clone the Repo & Run
```bash
git clone https://github.com/aqeelkhadim1/BlazorCsvJsonDemo.git
cd BlazorCsvJsonDemo
dotnet run
```
### 3. Test the Endpoints
Change the local host based on your's
- API Endpoint → http://localhost:5271/api/csv-to-json
- Blazor Page → http://localhost:5271/csv-to-json
