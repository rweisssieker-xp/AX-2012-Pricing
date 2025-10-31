# Order Management System - Quick Start Guide

## Was wurde erstellt?

Eine browserbasierte Auftragserfassung mit **vollständig replizierter AX 2012 R3 CU13 Pricing-Logik**.

### ✅ Fertige Komponenten

1. **SQL Server Datenbank** - Vollständiges Schema mit AX 2012 Strukturen
2. **Trade Agreement Engine** - Komplette Pricing-Logik (Handelsvereinbarungen)
3. **.NET 8 Web API** - Backend mit Pricing-Endpoints
4. **Demo-Daten** - 10 Kunden, 25 Artikel, diverse Trade Agreements

### Pricing Features (AX 2012 kompatibel)

- ✅ **Preis (Verkauf)** - Trade Agreements mit Hierarchie
- ✅ **Zeilenrabatt (Verkauf)** - Prozentuale und Festbetrag-Rabatte
- ✅ **Sammelrabatt (Verkauf)** - Basierend auf Anzahl Zeilen
- ✅ **Verkaufsrabatt (Summe)** - Basierend auf Auftragssumme
- ✅ **Mengenrabatte** - Quantity Breaks (Staffelpreise)
- ✅ **Rabatt-Hierarchie** - Table/Table → Group/Group → All/All
- ✅ **Gültigkeitsdaten** - Von/Bis Datumsbereich

## Installation & Start

### 1. Datenbank erstellen

```powershell
# In SQL Server Management Studio oder sqlcmd:
cd C:\tmp\ollies\OrderManagement\Database

# Datenbank erstellen
sqlcmd -S localhost -i 01_CreateDatabase.sql

# Tabellen erstellen
sqlcmd -S localhost -d OrderManagement -i 02_CreateTables.sql

# Demo-Daten einfügen
sqlcmd -S localhost -d OrderManagement -i 03_SeedData.sql
```

**Hinweis**: Passen Sie den Server-Namen an (z.B. `localhost\SQLEXPRESS`)

### 2. Backend starten

```powershell
cd C:\tmp\ollies\OrderManagement\Backend\OrderManagement.API

# Build
dotnet build

# Starten
dotnet run
```

Das Backend läuft dann auf: **https://localhost:7001** (oder ähnlich - siehe Console Output)

### 3. API testen (Swagger)

Öffnen Sie im Browser: https://localhost:7001

Sie sehen die Swagger UI mit allen verfügbaren Endpoints.

### Health-Check

```http
GET https://localhost:7001/api/health/db
```

## Pricing Engine Demo

### Test 1: VIP-Kunde bekommt Sonderpreis

```http
GET https://localhost:7001/api/pricing/demo/CUST-003/ITEM-5001?quantity=1
```

**Erwartetes Ergebnis:**
```json
{
  "customer": "CUST-003",
  "item": "ITEM-5001",
  "quantity": 1,
  "basePrice": 849.99,      // Statt 899.99 (VIP Preis)
  "finalPrice": 764.99,      // Nach 10% VIP Rabatt
  "lineDiscountPercent": 10,
  "savings": 135.00,
  "calculationSteps": [
    "Customer: Weber Industries (Group: VIP)",
    "Item: Laptop 15 inch (Group: COMP)",
    "Applied Trade Agreement Price: 849.99 EUR [Table/Table]",
    "Applied Line Discount: 10.00% [Group/All]"
  ]
}
```

### Test 2: Mengenrabatt (Quantity Breaks)

```http
GET https://localhost:7001/api/pricing/demo/CUST-007/ITEM-1001?quantity=50
```

**Erwartetes Ergebnis:**
- Bei 1-9 Stück: 29.99 EUR
- Bei 10-49 Stück: 27.99 EUR
- Bei 50-99 Stück: **25.99 EUR** ← Dieser Preis wird angewendet
- Bei 100+ Stück: 23.99 EUR

### Test 3: Wholesale Kunde + Electronics Rabatt

```http
GET https://localhost:7001/api/pricing/demo/CUST-001/ITEM-1003?quantity=1
```

**Ergebnis:**
- Müller GmbH (WHOLESALE)
- Bluetooth Speaker (ELEC)
- 5% Rabatt auf Electronics für Wholesale
- 15% Rabatt auf Office (nicht relevant hier)

## Demo-Daten Übersicht

### Kunden

| ID | Name | Gruppe | Besonderheiten |
|----|------|--------|----------------|
| CUST-003 | Weber Industries | VIP | -10% auf alles, Sonderpreise |
| CUST-009 | Meyer Premium | VIP | -10% auf alles |
| CUST-001 | Müller GmbH | WHOLESALE | -15% auf Office, -5% auf Electronics |
| CUST-004 | Fischer Trading | WHOLESALE | -5% auf Electronics |

### Artikel (Auszug)

| ID | Name | Preis | Gruppe |
|----|------|-------|--------|
| ITEM-5001 | Laptop 15 inch | 899.99 | COMP |
| ITEM-1001 | Wireless Mouse | 29.99 | ELEC |
| ITEM-2002 | Cordless Drill | 149.99 | TOOL |
| ITEM-3001 | Paper A4 | 4.99 | OFFICE |

### Trade Agreements Beispiele

1. **VIP Laptop-Preis**: Weber Industries bekommt Laptop für 849.99 statt 899.99
2. **VIP Gruppenrabatt**: Alle VIP-Kunden -10% auf alles
3. **Mengenstaffeln Mouse**: 10-49: 27.99, 50-99: 25.99, 100+: 23.99
4. **Sammelrabatt**: Ab 5 Positionen -3% auf Gesamtsumme
5. **Auftragssummenrabatt**: Ab 1000 EUR -2%, ab 5000 EUR -5%

## Struktur der Lösung

```
OrderManagement/
├── Database/
│   ├── 01_CreateDatabase.sql       ✅ Datenbank erstellen
│   ├── 02_CreateTables.sql         ✅ Alle Tabellen (AX 2012 kompatibel)
│   └── 03_SeedData.sql             ✅ Demo-Daten
│
├── Backend/OrderManagement.API/
│   ├── Models/
│   │   ├── TradeAgreement.cs       ✅ AX 2012 Enums & Models
│   │   └── Entities.cs             ✅ Alle Entities (Customer, Item, etc.)
│   ├── Services/
│   │   └── PricingEngine.cs        ✅ Vollständige AX 2012 Pricing-Logik
│   ├── Data/
│   │   └── OrderManagementDbContext.cs ✅ Entity Framework Context
│   ├── Controllers/
│   │   └── PricingController.cs    ✅ API Endpoints
│   ├── Program.cs                  ✅ Konfiguration
│   └── appsettings.json            ✅ Connection String
│
└── Frontend/                       ✅ React + Vite + TS + MUI
```

## Nächste Schritte

### Option 1: Weitere Backend-Features hinzufügen
- Komplette CRUD APIs für Kunden, Artikel, Aufträge
- Auftrags-Erfassungs-API
- PDF-Generierung für Auftragsbestätigungen
- Authentifizierung (JWT)

### Option 2: Frontend
- React App mit TypeScript
- Order Entry UI
- Customer/Item Search
- Real-time Price Calculation

### Frontend starten

```powershell
cd OrderManagement/Frontend
npm install
npm run dev
```

### Option 3: Testen und Customizen
- Eigene Trade Agreements hinzufügen
- Eigene Kunden und Artikel
- Pricing-Logik anpassen

## Troubleshooting

### Datenbank-Verbindung fehlschlägt

Passen Sie die Connection String in `appsettings.json` an:

```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=OrderManagement;Trusted_Connection=True;TrustServerCertificate=True;"
```

Oder mit SQL Authentication:
```json
"DefaultConnection": "Server=localhost;Database=OrderManagement;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
```

### Port bereits belegt

Das Backend wählt automatisch einen freien Port. Schauen Sie in der Console nach dem tatsächlichen Port.

## Trade Agreement Logik im Detail

### Pricing-Hierarchie (AX 2012 Standard)

Die Pricing Engine sucht in dieser Reihenfolge nach Preisen/Rabatten:

1. **Table/Table** - Spezifischer Kunde + Spezifischer Artikel (höchste Priorität)
2. **Table/Group** - Spezifischer Kunde + Artikelgruppe
3. **Table/All** - Spezifischer Kunde + Alle Artikel
4. **Group/Table** - Kundengruppe + Spezifischer Artikel
5. **Group/Group** - Kundengruppe + Artikelgruppe
6. **Group/All** - Kundengruppe + Alle Artikel
7. **All/Table** - Alle Kunden + Spezifischer Artikel
8. **All/Group** - Alle Kunden + Artikelgruppe
9. **All/All** - Alle Kunden + Alle Artikel (niedrigste Priorität)

Bei gleicher Hierarchie-Stufe gewinnt die höchste Mengenstaffel, die die Menge erfüllt.

### Rabatt-Reihenfolge

1. **Preis bestimmen** (RelationType 0)
2. **Zeilenrabatt anwenden** (RelationType 1)
3. **Sammelrabatt anwenden** auf Auftragssumme (RelationType 2)
4. **Verkaufsrabatt anwenden** auf Auftragssumme (RelationType 3)

## Support

Alle Passwörter für Demo-User: **Demo123!**

Users:
- admin@company.com - Admin
- manager@company.com - Sales Manager
- sales1@company.com - Sales Rep

---

**Status:** ✅ Datenbank & Pricing Engine fertig | ⏳ Frontend & Zusatz-Features offen

Viel Erfolg mit der Order Management Anwendung!
