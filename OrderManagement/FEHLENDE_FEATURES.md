# Fehlende Features - Checkliste

## 🔐 Authentication & Authorization

⚠️ **NICHT BENÖTIGT** - System läuft ohne Login/Authentication

- ✅ Backend ist ohne Auth konfiguriert (JWT auskommentiert)
- ✅ Frontend benötigt kein Login-System
- ✅ `CreatedBy`/`ModifiedBy` können als "System" bleiben

---

## 📄 PDF-Funktionalität

### Backend
- ✅ **PdfService.cs** existiert bereits
- ❌ **PDF-Endpoint** fehlt in SalesOrdersController
  - GET `/api/salesorders/{id}/pdf` - Auftragsbestätigung generieren

### Frontend
- ❌ **PDF-Download-Button** in OrderEdit.tsx
- ❌ **PDF-Viewer** Komponente (optional, falls inline angezeigt werden soll)

---

## 📊 Dashboard

### Frontend
- ❌ **Dashboard-Seite** (`src/pages/Dashboard/Index.tsx`)
  - KPIs: Anzahl Aufträge, Umsatz, offene Aufträge
  - Charts: Umsatzverlauf, Top-Kunden
  - Quick Actions: Neuer Auftrag, etc.

### Backend
- ❌ **Dashboard-Endpoint** (`GET /api/dashboard/stats`)
  - Aggregierte Statistiken für Dashboard

---

## 🎨 UI/UX Verbesserungen

### Frontend
- ⚠️ **Navigation Menu** - MenuIcon funktioniert noch nicht
  - Drawer mit Navigation: Orders, Pricing, Dashboard, Admin
- ❌ **Breadcrumbs** - Navigation-Hierarchie anzeigen
- ❌ **Loading States** - Verbesserte Loading-Indikatoren
- ❌ **Error Handling** - Error Boundaries, Toast-Notifications
- ❌ **Responsive Design** - Mobile-Optimierung prüfen

---

## 🔧 Code-TODOs

### Backend
1. ✅ **SalesOrdersController.cs** - `CreatedBy = "System"` ist gewollt (kein Login)

2. **Program.cs** (Zeile 115)
   ```csharp
   database = "connected" // TODO: Check actual DB connection
   ```
   → Bereits teilweise implementiert in `/api/health/db`, aber Health-Check könnte verbessert werden

---

## 📋 Weitere Features (optional)

### Backend
- ❌ **Email-Versand** - Auftragsbestätigungen per E-Mail
- ❌ **Excel Export** - Auftragsliste exportieren
- ❌ **Batch-Operations** - Mehrere Aufträge gleichzeitig bearbeiten
- ❌ **Audit Trail Endpoint** - Änderungshistorie abrufen

### Frontend
- ❌ **Order Templates** - Gespeicherte Auftragsvorlagen
- ❌ **Order Copy** - Auftrag kopieren
- ❌ **Advanced Filters** - Erweiterte Filteroptionen in Order List
- ❌ **Print View** - Druckoptimierte Ansicht
- ❌ **Dark Mode** - Theme-Switching

---

## 🚀 Deployment & Production

- ❌ **Docker Container** - Dockerfile für Backend + Frontend
- ❌ **Docker Compose** - Gesamte Stack-Orchestrierung
- ❌ **Environment Variables** - Production Config
- ❌ **CI/CD Pipeline** - GitHub Actions / Azure DevOps
- ❌ **Database Migrations** - EF Core Migrations statt SQL Scripts

---

## 📝 Dokumentation

- ✅ README.md vorhanden
- ✅ QUICK_START.md vorhanden
- ✅ ZUSAMMENFASSUNG.md vorhanden
- ⚠️ **API-Dokumentation** - Swagger vorhanden, aber könnte erweitert werden
- ❌ **Architektur-Dokumentation** - System-Design, Datenfluss
- ❌ **Deployment-Guide** - Production Setup

---

## ✅ Bereits implementiert

- ✅ Datenbank Schema vollständig
- ✅ Pricing Engine (AX 2012 kompatibel)
- ✅ Alle CRUD APIs für Customers, Items, Orders
- ✅ Frontend: Order Entry, Order List, Pricing Simulator
- ✅ Trade Agreements Import/Export
- ✅ Pricing Trace & Audit
- ✅ Recommendations Service
- ✅ I18n (Deutsch/Englisch)

---

## 🎯 Prioritäten

### Hoch (Kernfunktionalität)
1. **PDF-Generierung** - Auftragsbestätigungen
2. **Navigation Menu** - App-Struktur verbessern
3. **Dashboard** - Übersicht & KPIs

### Mittel (Benutzerfreundlichkeit)
4. **Error Handling** - Bessere Fehlerbehandlung
5. **Loading States** - UX-Verbesserungen
6. **Breadcrumbs** - Navigation-Hierarchie

### Niedrig (Nice-to-have)
7. **Advanced Features** - Templates, Export, etc.
8. **Deployment** - Docker, CI/CD
9. **Dokumentation** - Erweiterte Docs

---

*Stand: Aktuelle Codebase-Analyse*

