# Leave Management System

A RESTful Web API for managing employee leave requests, approvals, and leave balances.

## Features

- Submit leave requests
- Approve or reject requests
- Track leave balances per employee
- Leave history and status tracking
- Interactive API documentation via Swagger

## Tech Stack

- C# / .NET 9 (ASP.NET Core Web API)
- Entity Framework Core 9
- SQL Server
- Swagger (Swashbuckle)

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (Express)
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository



## Typical flow

### One-time setup (HR Admin) — order matters
1. **Sync employees** — `PUT /api/v1/employees/{employeeNo}`
2. **Create leave types** — `PUT /api/v1/leave-types/{code}` (e.g. `VL`, `SL`)
3. **Set yearly credits per employee and type** —
   `PUT /api/v1/employees/{employeeNo}/leave-credits/{leaveTypeCode}/{year}`

Credits must exist before a request can be filed. With no credit row, the total is 0
and the submit is rejected as insufficient.

### Request cycle (repeats for every leave)
1. **Check balance** — `GET /api/v1/employees/{employeeNo}/leave-balances?year=`
2. **Submit** — `POST /api/v1/leave-requests` → status `Pending` (days are reserved)
3. **Decide** — `POST /api/v1/leave-requests/{id}/approve` or `/reject` (reject needs a remark)
4. **Check again** — approved days are deducted permanently; rejected days are released

```mermaid
stateDiagram-v2
    [*] --> Pending: Submit (rules pass)
    Pending --> Approved: Approve (credits re-checked)
    Pending --> Rejected: Reject (remark required)
    Approved --> [*]
    Rejected --> [*]
```

```mermaid
flowchart LR
    A[Sync employee] --> B[Create leave type]
    B --> C[Set yearly credits]
    C --> D[Submit request]
    D -->|400 rule broken| D
    D --> E{Pending}
    E -->|Approve| F[Approved: credits deducted]
    E -->|Reject + remark| G[Rejected: credits released]
    F --> H[Check balance]
    G --> H
    H --> D
```

### Credit formula
`available = total - approved - pending`
