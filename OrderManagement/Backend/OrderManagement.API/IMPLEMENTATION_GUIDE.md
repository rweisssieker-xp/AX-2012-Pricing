# Order Management System - Implementierungsanleitung

## Übersicht

Dieses System ist eine vollständige browserbasierte Auftragserfassung mit AX 2012 R3 CU13 kompatibler Pricing-Logik.

## Bereits implementiert

### 1. Datenbank (Database/)
- ✅ Vollständiges SQL Server Schema
- ✅ AX 2012 kompatible Tabellen für Trade Agreements
- ✅ Demo-Daten mit 10 Kunden, 25 Artikeln
- ✅ Trade Agreement Beispiele (Preise, Rabatte, Mengenstaffeln)

### 2. Pricing Engine (Backend/Services/PricingEngine.cs)
- ✅ Vollständige AX 2012 Pricing-Logik
- ✅ Trade Agreement Hierarchie (Table/Table bis All/All)
- ✅ Preis (Verkauf) - RelationType 0
- ✅ Zeilenrabatt (Verkauf) - RelationType 1
- ✅ Sammelrabatt (Verkauf) - RelationType 2
- ✅ Verkaufsrabatt (Summe) - RelationType 3
- ✅ Mengenrabatte (Quantity Breaks)
- ✅ Gültigkeitsdaten
- ✅ Währungsunterstützung

## Noch zu implementieren

### Backend

Die folgenden Dateien müssen noch erstellt werden:

1. **Data/OrderManagementDbContext.cs** - Entity Framework DbContext
2. **Models/** - Alle Entity-Modelle (Customer, Item, SalesOrder, etc.)
3. **Controllers/AuthController.cs** - JWT Authentication
4. **Controllers/CustomersController.cs** - Kunden-API
5. **Controllers/ItemsController.cs** - Artikel-API
6. **Controllers/SalesOrdersController.cs** - Auftrags-API
7. **Services/PdfService.cs** - PDF-Generierung mit QuestPDF
8. **Program.cs** - API Konfiguration

### Frontend (React + TypeScript)

1. **Setup** - Create React App mit TypeScript
2. **Authentication** - Login-Formular, JWT Token Management
3. **Order Entry UI** - Multi-Line Order Entry mit Autocomplete
4. **Customer/Item Search** - Suchfunktionen
5. **Price Display** - Echtzeitanzeige von Preisen und Rabatten
6. **Order List** - Auftragsübersicht mit Filtern
7. **PDF Viewer** - Auftragsbestätigung anzeigen

## Schnellstart-Optionen

### Option A: Vollständige manuelle Implementierung
Ich kann alle fehlenden Dateien erstellen. Das würde jedoch sehr viel Code sein.

### Option B: Komprimierte Basisimplementierung
Ich erstelle eine funktionierende Minimalversion mit:
- Basic CRUD APIs
- Einfache React UI
- Pricing Engine Integration
- Login/Authentication

Sie können diese dann erweitern.

### Option C: Focus auf Pricing Engine Demo
Ich erstelle eine einfache Console-App oder API-Endpoint, der die Pricing Engine demonstriert:
- Input: Customer, Item, Quantity
- Output: Calculated Price mit allen angewendeten Rabatten
- Zeigt die komplette AX 2012 Logik in Aktion

## Pricing Engine Nutzung

```csharp
// Beispiel: Preis für eine Zeile berechnen
var pricingEngine = new PricingEngine(dbContext);

var result = await pricingEngine.CalculateLinePrice(
    customerId: "CUST-003",        // Weber Industries (VIP)
    itemId: "ITEM-5001",            // Laptop
    quantity: 10,                    // 10 Stück
    unitId: "PCS",
    currencyCode: "EUR",
    orderDate: DateTime.Now
);

// result.BasePrice = 849.99 (VIP-Preis statt 899.99)
// result.LineDiscountPercent = 10% (VIP Rabatt)
// result.FinalPrice = 764.99 pro Stück
// result.CalculationSteps = Alle angewendeten Regeln
```

## Nächste Schritte

**Was möchten Sie?**

1. **Demo der Pricing Engine** - Schnelle Console-App zum Testen
2. **Vollständiges Backend** - Alle APIs fertig implementieren
3. **Backend + Frontend** - Komplette Anwendung
4. **Nur kritische Features** - Auftragserfassung mit Pricing, ohne Extras

Bitte wählen Sie, damit ich gezielt weitermachen kann!
