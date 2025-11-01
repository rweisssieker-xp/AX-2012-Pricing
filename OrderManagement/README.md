# Order Management System

Browserbasierte Auftragserfassung mit AX 2012 R3 Pricing-Logik

## Features

### Auftragserfassung
- Multi-Line Order Entry
- Kundensuche mit Autocomplete
- Artikelsuche mit Lagerbestand
- Auftrags-Templates
- Kopieren von Aufträgen

### AX 2012 Pricing Engine (vollständig repliziert)
- **Trade Agreements (Handelsvereinbarungen)**
  - Preis (Verkauf) - Kunde/Artikel spezifisch
  - Zeilenrabatt (Verkauf)
  - Sammelrabatt (Verkauf)
  - Verkaufsrabatt

- **Rabatt-Hierarchie**
  - Tabelle/Tabelle (Kunde-Artikel)
  - Tabelle/Gruppe (Kunde-Artikelgruppe)
  - Gruppe/Tabelle (Kundengruppe-Artikel)
  - Gruppe/Gruppe (Kundengruppe-Artikelgruppe)
  - Alle/Alle

- **Weitere Pricing Features**
  - Gültigkeitsdaten (von-bis)
  - Mengenrabatte (Quantity Breaks)
  - Währungskonvertierung
  - Einheitenumrechnung
  - Rabattkombination nach AX-Regeln

### Workflow
- Status-Management (Draft → Pending → Confirmed → Processing)
- Genehmigungsworkflow
- Notizen und Kommentare
- Audit Trail

### Reporting
- Auftragsbestätigung (PDF)
- Dashboard mit KPIs
- Excel Export
- Filterbare Auftragsübersicht

### Benutzerverwaltung
- Rollenbasierte Berechtigungen
- Audit Log
- 40+ Benutzer Support

## Technologie-Stack

### Backend
- .NET 8.0 Web API
- Entity Framework Core 8
- SQL Server 2019+
- JWT Authentication
- QuestPDF (PDF Generation)

### Frontend
- React 18 mit TypeScript
- Material-UI (MUI)
- React Query
- Axios
- React Router

## Setup

### Voraussetzungen
- .NET 8 SDK
- Node.js 18+
- SQL Server 2019+ oder SQL Server Express
- Docker (optional)

### Installation

#### 1. Datenbank Setup
```bash
cd Database
sqlcmd -S localhost -i 01_CreateDatabase.sql
sqlcmd -S localhost -d OrderManagement -i 02_CreateTables.sql
sqlcmd -S localhost -d OrderManagement -i 03_SeedData.sql
```

#### 2. Backend Setup
```bash
cd Backend
dotnet restore
dotnet ef database update
dotnet run
```
Backend läuft auf: https://localhost:7001

#### 3. Frontend Setup
```bash
cd Frontend
npm install
npm run dev
```
Frontend läuft auf: http://localhost:5173 (Vite)

### Docker Setup
```bash
docker-compose up -d
```

## Standard-Benutzer (Demo)

- **Admin**: admin@company.com / Admin123!
- **Sales Manager**: manager@company.com / Manager123!
- **Sales Rep**: sales@company.com / Sales123!

## Konfiguration

Passen Sie die Verbindungsstrings in `Backend/appsettings.json` an:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## API Dokumentation

Swagger UI: https://localhost:7001/swagger
- **Client SDKs generieren**

PowerShell (Windows):

```powershell
cd OrderManagement/tools
./generate-clients.ps1
```

Ergebnis: C# Client unter `Backend/OrderManagement.Client/Generated/ApiClient.cs`.

Zusätzliche Endpoints:
- Health DB: `GET /api/health/db`
- Auftrag als PDF: `GET /api/salesorders/{id}/confirmation.pdf`
- Auftrag als CSV: `GET /api/salesorders/{id}/export`

## Lizenz

Proprietär - Interner Gebrauch
