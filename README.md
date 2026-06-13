# unit-conversion-api

# Unit Conversion API

## Overview

This is an ASP.NET Core Web API that performs unit conversions between different measurement units.

Supported conversions:

* Meter ↔ Feet
* Kilogram (Kg) ↔ Pound
* Celsius ↔ Fahrenheit

The API accepts a value, source unit, and target unit, then returns the converted result.

---

## Technologies Used

* ASP.NET Core Web API
* C#
* Swagger/OpenAPI
* Dependency Injection

---

## Project Structure

```text
Controllers/
Interface/
Models/
Services/
Properties/

Program.cs
appsettings.json
UnitConversion.csproj
```

---

## How to Run the Application

### Prerequisites

* .NET SDK installed
* Visual Studio 2022 or later

### Steps

1. Clone the repository

```bash
git clone <repository-url>
```

2. Navigate to the project directory

```bash
cd UnitConversion
```

3. Restore packages

```bash
dotnet restore
```

4. Build the project

```bash
dotnet build
```

5. Run the application

```bash
dotnet run
```

---

## Swagger UI

After running the application, open:

```text
https://localhost:<port>/swagger
```

Swagger provides an interactive interface to test all API endpoints.

---

## API Endpoint

### Convert Units

**POST** `/api/conversion`

#### Request

```json
{
  "value": 100,
  "fromUnit": "kg",
  "toUnit": "pound"
}
```

#### Response

```json
{
  "originalValue": 100,
  "fromUnit": "kg",
  "toUnit": "pound",
  "convertedValue": 220.462,
  "conversionSummary": "100 kg = 220.462 pound"
}
```

---

## Supported Conversions

| From       | To         |
| ---------- | ---------- |
| Meter      | Feet       |
| Feet       | Meter      |
| Kg         | Pound      |
| Pound      | Kg         |
| Celsius    | Fahrenheit |
| Fahrenheit | Celsius    |

---

## Error Handling

If an unsupported conversion is requested, the API returns an appropriate error response.

Example:

```json
{
  "message": "Conversion from meter to celsius is not supported."
}
```

---

## Author
Sunny Shinde
