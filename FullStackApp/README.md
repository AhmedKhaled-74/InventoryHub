# InventoryHub - Full-Stack Inventory Management System

InventoryHub is a full-stack inventory management application built with Blazor WebAssembly (front-end) and ASP.NET Core Minimal API (back-end). This project demonstrates seamless integration between front-end and back-end components, with a focus on proper JSON structuring, error handling, and performance optimization.

## 🚀 Project Overview

This application allows users to view product details from a back-end API. The project was developed across four activities, each building upon the previous work:

- **Activity 1**: Initial integration code generation
- **Activity 2**: Debugging and resolving integration issues
- **Activity 3**: Implementing structured JSON responses with nested objects
- **Activity 4**: Performance optimization and code consolidation

## 📁 Project Structure

```
FullStackApp/
├── ClientApp/              # Blazor WebAssembly Front-End
│   ├── Pages/
│   │   └── FetchProducts.razor  # Main product display component
│   ├── Layout/
│   │   └── NavMenu.razor        # Navigation menu
│   └── Program.cs               # Application startup configuration
├── ServerApp/              # ASP.NET Core Minimal API Back-End
│   └── Program.cs          # API endpoints and configuration
├── FullStackSolution.sln   # Visual Studio solution file
└── README.md               # This file
```

## 🛠️ Technologies Used

- **.NET 9.0**
- **Blazor WebAssembly** - Front-end framework
- **ASP.NET Core Minimal API** - Back-end API
- **System.Text.Json** - JSON serialization/deserialization
- **Bootstrap** - UI styling

## 📋 Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or later
- A code editor (Visual Studio Code, Visual Studio, or Rider)
- Two terminal windows (one for each application)

## 🚀 Getting Started

### 1. Clone or Navigate to the Project

```bash
cd FullStackApp
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Back-End (ServerApp)

Open a terminal and run:

```bash
cd ServerApp
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5246`
- Endpoint: `http://localhost:5246/api/productlist`

### 4. Run the Front-End (ClientApp)

Open a **new terminal** and run:

```bash
cd ClientApp
dotnet run
```

The Blazor application will open in your browser (typically at `http://localhost:5037`).

### 5. Access the Application

1. Navigate to the "Products" link in the navigation menu
2. View the product list with categories, prices, and stock information

## 🔧 Key Features

### Front-End (ClientApp)

- **Product List Display**: Shows products with name, price, category, stock, and ID
- **Error Handling**: Comprehensive error handling for API failures, timeouts, and malformed JSON
- **Performance Optimization**: Prevents redundant API calls on component re-renders
- **Loading States**: User-friendly loading indicators

### Back-End (ServerApp)

- **RESTful API**: Clean Minimal API endpoint for product data
- **CORS Configuration**: Properly configured for cross-origin requests
- **Response Caching**: Implements caching headers to reduce server load
- **Structured JSON**: Returns well-structured JSON with nested category objects

## 📡 API Endpoints

### GET /api/productlist

Returns a list of products with nested category information.

**Response Example:**
```json
[
  {
    "id": 1,
    "name": "Laptop",
    "price": 1200.50,
    "stock": 25,
    "category": {
      "id": 101,
      "name": "Electronics"
    }
  },
  {
    "id": 2,
    "name": "Headphones",
    "price": 50.00,
    "stock": 100,
    "category": {
      "id": 102,
      "name": "Accessories"
    }
  }
]
```

## 🎯 Performance Optimizations

1. **Response Caching**: Back-end implements cache headers (60-second cache)
2. **Redundant Call Prevention**: Front-end prevents multiple simultaneous API calls
3. **Efficient JSON Deserialization**: Uses System.Text.Json for optimal performance
4. **Error Handling**: Prevents unnecessary retries on known errors

## 🐛 Troubleshooting

### CORS Errors

If you encounter CORS errors:
- Ensure the ServerApp is running before starting the ClientApp
- Verify the CORS configuration in `ServerApp/Program.cs`

### API Not Responding

- Check that the ServerApp is running on port 5246
- Verify the API endpoint URL in `FetchProducts.razor` matches your server port
- Check browser console for detailed error messages

### Products Not Displaying

- Ensure both applications are running
- Check browser developer tools (F12) for console errors
- Verify the JSON response structure matches the Product model

## 📝 Development Notes

### Code Comments

All code files include comments documenting:
- Microsoft Copilot's contributions to development
- Specific optimizations and improvements
- Activity-by-activity development progress

### Error Handling

The application implements comprehensive error handling for:
- HTTP request failures
- JSON deserialization errors
- Network timeouts
- Unexpected exceptions

## 🔄 Development Activities Summary

1. **Activity 1**: Created initial integration between Blazor front-end and Minimal API back-end
2. **Activity 2**: Fixed API route mismatches, CORS issues, and improved JSON error handling
3. **Activity 3**: Implemented nested JSON structures with Category objects
4. **Activity 4**: Optimized performance, added caching, and consolidated code

## 📚 Additional Resources

- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [ASP.NET Core Minimal APIs](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis)
- [System.Text.Json](https://learn.microsoft.com/en-us/dotnet/api/system.text.json)

## 👥 Contributing

This project was developed as part of a capstone project demonstrating full-stack development with Microsoft Copilot assistance.

## 📄 License

This project is for educational purposes.

---

**Note**: This project was developed with assistance from Microsoft Copilot. See `REFLECTION.md` for detailed insights on the development process and Copilot's contributions.

