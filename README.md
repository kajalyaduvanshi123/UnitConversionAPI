# Unit Conversion API

## Overview

Unit Conversion API is a RESTful ASP.NET Core Web API built using .NET. It allows users to convert values between different measurement units such as temperature and weight.

The project is designed with a clean and maintainable structure using Controllers, Services, Interfaces, Models, and Converter classes to support future scalability and additional conversion types.

---

## Technology Stack

* ASP.NET Core Web API
* .NET 
* C#
* Visual Studio 2026
* Postman

---

## Project Structure

text
Controllers/
Services/
Interfaces/
Models/
Converters/
Program.cs
appsettings.json


---

## Features

### Temperature Conversion

* Celsius → Fahrenheit
* Fahrenheit → Celsius

### Weight Conversion

* Kilogram → Pound
* Pound → Kilogram

---

## API Endpoint

### Convert Units

*POST*

http
https://localhost:7223/api/conversion


---

## Request Body

json
{
  "value": 100,
  "fromUnit": "Celsius",
  "toUnit": "Fahrenheit"
}


---

## Sample Response

json
{
  "originalValue": 100,
  "fromUnit": "Celsius",
  "toUnit": "Fahrenheit",
  "convertedValue": 212
}


---

## How to Run the Project

### Prerequisites

* .NET SDK
* Visual Studio 2026
* Postman

### Steps

1. Clone or download the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages if prompted.
4. Press *F5* or click *Run*.
5. The API will start locally.

Example:

text
https://localhost:7223


---

## Testing Using Postman

1. Open Postman.
2. Create a new POST request.
3. Enter the endpoint:

text
https://localhost:7223/api/conversion


4. Select:

   * Body → Raw
   * JSON

5. Paste the request body:

json
{
  "value": 100,
  "fromUnit": "Celsius",
  "toUnit": "Fahrenheit"
}


6. Click *Send*.
7. Verify the response.

---

## Design Decisions

* Separation of concerns using Controllers, Services, Interfaces, and Models.
* Converter logic isolated into dedicated converter classes.
* Dependency Injection used for service management.
* Structure designed to support additional conversion categories with minimal changes.
* Error handling implemented to return meaningful responses for unsupported conversions.

---

## Future Improvements

* Add Length Conversion (Meter, Kilometer, Feet, Inch, etc.).
* Store conversion definitions in a database.
* Add unit tests.
* Add Swagger/OpenAPI documentation.
* Support additional measurement categories.

---