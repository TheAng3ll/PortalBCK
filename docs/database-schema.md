# Esquema de base de datos — Portal de Inversores

Documento de referencia alineado con el plan de producto y con las pantallas actuales de la app iOS (propiedades, documentos, perfil/cliente).

## Visión general (tablas actuales en dominio)

| Tabla | Rol | Uso en la app |
|-------|-----|----------------|
| **Investors** | Cliente / inversor autenticable | Perfil, login, KYC a nivel usuario |
| **Properties** | Inversión inmobiliaria por inversor | Lista y detalle de propiedades |
| **PropertyPerformances** | Punto de serie temporal (valor, renta, gastos) | Gráficos de valor / tendencia |
| **Documents** | Archivos de portafolio (contratos, estados de cuenta, etc.) | Pestaña Documentos (documentos “de negocio”) |
| **RefreshTokens** | Sesiones / rotación de tokens | Auth |

Relaciones principales:

- Un **Investor** tiene muchas **Properties** y muchos **Documents** (documentos solo de inversor).
- Una **Property** tiene muchos **PropertyPerformances** y muchos **Documents** (documentos ligados a esa propiedad).
- **Document** puede ser `InvestorId` y/o `PropertyId` (según reglas de negocio).

```mermaid
erDiagram
    Investors ||--o{ Properties : owns
    Investors ||--o{ Documents : has
    Properties ||--o{ PropertyPerformances : history
    Properties ||--o{ Documents : has
    Investors ||--o{ RefreshTokens : sessions

    Investors {
        uniqueidentifier Id PK
        nvarchar Email
        nvarchar FirstName
        nvarchar LastName
        nvarchar PhoneNumber
        int Type
        int KycStatus
        datetime2 DateOfBirth
        nvarchar PasswordHash
    }

    Properties {
        uniqueidentifier Id PK
        uniqueidentifier InvestorId FK
        nvarchar Name
        nvarchar Address
        nvarchar City
        nvarchar State
        nvarchar Country
        int Type
        decimal PurchasePrice
        decimal CurrentValue
        datetime2 PurchaseDate
        int Status
    }

    PropertyPerformances {
        uniqueidentifier Id PK
        uniqueidentifier PropertyId FK
        datetime2 Date
        decimal Value
        decimal RentalIncome
        decimal Expenses
    }

    Documents {
        uniqueidentifier Id PK
        uniqueidentifier InvestorId FK
        uniqueidentifier PropertyId FK
        nvarchar Title
        int Type
        nvarchar FileName
        nvarchar FileUrl
        nvarchar ContentType
        bigint FileSize
        datetime2 UploadedAt
        bit IsConfidential
    }
```

Campos de auditoría (`CreatedAt`, `UpdatedAt`, …) vienen de `AuditableEntity` en todas las entidades que lo heredan.

---

## Mapeo a pantallas iOS (estado objetivo)

### Clientes / perfil (`Investor`)

- **Backend:** tabla `Investors` (email, nombre, teléfono, tipo, `KycStatus`, `PasswordHash`).
- **App:** modelo `Investor.swift` (perfil editable). Falta exponer vía API campos extra del dominio si el perfil los muestra (tipo, KYC, etc.).

### Propiedades (`Property` en Swift)

- **Backend hoy:** `PurchasePrice` ≈ “invertido”, `CurrentValue`, `PurchaseDate`, dirección, `PropertyType`, `PropertyStatus`.
- **App iOS además usa:** `imageUrl`, `annualYield`, `monthlyIncome`, `monthlyPayments[]` (historial por mes con `amount`, `yieldPercentage`, `isPaid`, `paidDate`).

**Brecha:** conviene añadir (en una siguiente migración) algo como:

| Extensión propuesta | Tabla / columna | Notas |
|---------------------|-----------------|--------|
| Imagen destacada | `Properties.ImageUrl` (nullable, max ~1000) | Miniatura en lista |
| Rendimiento anual explícito | `Properties.AnnualYieldPercent` (decimal) **o** derivarlo de reglas de negocio | La app lo muestra como % anual |
| Pagos / distribuciones mensuales | Nueva tabla **`PropertyMonthlyPayments`** | `PropertyId`, `Month` (primer día del mes), `Amount`, `YieldPercent`, `IsPaid`, `PaidDate` | Evita meter arrays en JSON si quieres consultas SQL claras |

`PropertyPerformance` ya cubre **valor** y opcionalmente renta/gastos por fecha; los **pagos mensuales fijos** de la UI pueden modelarse aparte para no mezclar “valoración” con “cashflow al inversor”.

### Documentos

Hay **dos conceptos** en la app:

1. **Documentos de portafolio** (contratos, estados de cuenta, fiscales) — alineados con `Documents` + `DocumentType` del backend.
2. **Documentos de identidad (KYC)** — modelo `IdentityDocument` en Swift (tipo INE/CURP, `status`, `rejectionReason`, metadatos). **No** está modelado como fila dedicada en el dominio .NET actual.

**Brecha:** tabla **`IdentityDocuments`** (o ampliar `Documents` con discriminador `Category = Portfolio | Identity` y columnas solo KYC). Esquema mínimo sugerido:

| Columna | Tipo |
|---------|------|
| `Id` | PK |
| `InvestorId` | FK → Investors |
| `Type` | enum (INE, CURP, …) |
| `Status` | enum (Pending, Uploaded, Verified, Rejected) |
| `FileName`, `FileUrl`, `ContentType`, `FileSize` | como Documents |
| `UploadedAt`, `VerifiedAt` | datetime2 nullable |
| `RejectionReason` | nvarchar nullable |
| `MetadataJson` | nvarchar(max) nullable | opcional: dimensiones, `capturedAt`, etc. |

Así la pestaña “Documentos” puede unificar dos fuentes en la API o exponer endpoints separados (`/documents` portafolio vs `/identity-documents` KYC).

---

## Resumen ejecutivo

- **Ya definido en código:** clientes (`Investors`), propiedades (`Properties`), historial de valor (`PropertyPerformances`), documentos de negocio (`Documents`), auth de sesión (`RefreshTokens`).
- **Para cerrar paridad con las vistas actuales:** columnas extra en `Properties`, tabla de **pagos mensuales**, y tabla (o extensión) para **KYC / identidad**.

Cuando implementes cambios, genera una migración EF Core nueva; no dupliques lógica de negocio en la app si puede calcularse en servidor con las mismas tablas.
