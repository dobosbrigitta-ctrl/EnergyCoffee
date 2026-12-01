\# EnergyCostCalculator



A C# / ASP.NET Core REST API for calculating energy costs based on electricity and gas consumption and country-specific energy tariffs.



\## Overview



EnergyCostCalculator is an independent backend component developed as part of the EnergyCoffee project.



Its responsibility is to calculate energy costs using consumption data (kWh), energy type, country code, and configured energy tariffs.



The service is designed to communicate with the main Java Spring Boot application through a REST API.



\## Technologies



\- C#

\- .NET 10

\- ASP.NET Core Web API

\- REST API

\- JSON

\- Swagger / OpenAPI



\## Current Features



\- Energy cost calculation based on kWh consumption

\- Support for electricity and gas

\- Country-specific tariff configuration

\- Configurable energy prices and currencies

\- REST API endpoint for cost calculation

\- Request validation



\## API Endpoint



\*\*POST\*\* `/api/EnergyCost/calculate`



\### Example Request



```json

{

&#x20; "countryCode": "FI",

&#x20; "consumptionKwh": 100,

&#x20; "energyType": 0

}

```



\## Architecture



EnergyCostCalculator is designed as a separate calculation service.



\## Planned Improvements



\- String-based JSON enum support

\- Additional country tariff configurations

\- Improved validation and error handling

\- Integration with the EnergyCoffee Java Spring Boot application

\- Azure deployment and workflow integration



\## Project Status



\*\*Under active development.\*\*

