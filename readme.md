# Powerplant Production Plan API

This API calculates a production plan for a set of powerplants based on a specific load and fuel prices, following a cost-efficient "Merit Order" algorithm.


---

## 🛠 Prerequisites
- [.NET 10 SDK](https://microsoft.com)
- [Docker](https://docker.com) (optional)

---

## 🏃 Getting Started

### 1. Build and Run locally
From the root directory:
```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the API
dotnet run --project PowerplantPlan.Api
```
The API will be available at: **http://localhost:8888**

### 2. Run with Docker
```bash
# Build the image
docker build -t powerplant-api .

# Run the container
docker run -p 8888:8888 powerplant-api
```

---

## 📖 API Documentation
Once the API is running, you can explore and test the endpoints using the **Scalar** interface:
- **UI**: [http://localhost:8888/scalar/v1](http://localhost:8888/scalar/v1)
- **OpenAPI Spec**: [http://localhost:8888/openapi/v1.json](http://localhost:8888/openapi/v1.json)

---

## 🧪 Testing
To run the unit tests:
```bash
dotnet test
```

---

## 📡 Usage Example
**POST** `/productionplan`
```json
{
    "load": 910,
    "fuels": {
        "gas(euro/MWh)": 13.4,
        "kerosine(euro/MWh)": 50.8,
        "co2(euro/ton)": 20,
        "wind(%)": 60
    },
    "powerplants": [
        { "name": "gasfiredbig1", "type": "gasfired", "efficiency": 0.53, "pmin": 100, "pmax": 460 },
        { "name": "gasfiredbig2", "type": "gasfired", "efficiency": 0.53, "pmin": 100, "pmax": 460 },
        { "name": "gasfiredsomewhatsmaller", "type": "gasfired", "efficiency": 0.37, "pmin": 40, "pmax": 210 },
        { "name": "tj1", "type": "turbojet", "efficiency": 0.3, "pmin": 0, "pmax": 16 },
        { "name": "windpark1", "type": "windturbine", "efficiency": 1, "pmin": 0, "pmax": 150 },
        { "name": "windpark2", "type": "windturbine", "efficiency": 1, "pmin": 0, "pmax": 36 }
    ]
}
```
