# Discount Code Server

A C# TCP server application for generating and managing discount codes with persistence and concurrent request handling.

## Features

- **Discount Code Generation**: Generate 7-8 character alphanumeric codes
- **Code Usage Tracking**: Track which codes have been used
- **Persistence**: Codes persist between server restarts (JSON file storage)
- **Concurrent Processing**: Handles multiple client requests simultaneously
- **TCP Communication**: Binary protocol over TCP sockets (no REST APIs)
- **Thread-Safe Operations**: Safe concurrent access to shared data

## Requirements Met

✅ **C# Programming Language**: Implemented in C# .NET 8.0  
✅ **Server-Side Implementation**: Complete TCP server with all required functionality  
✅ **Code Persistence**: JSON file storage for generated and used codes  
✅ **Code Length**: 7-8 characters during generation  
✅ **Random Generation**: Alphanumeric codes generated randomly  
✅ **No Duplicates**: Codes cannot repeat  
✅ **Single Use**: Each code can only be used once  
✅ **Multiple Generation**: Can generate codes repeatedly  
✅ **Max 2000 Codes**: Maximum 2000 codes per request  
✅ **Parallel Processing**: Handles multiple concurrent requests  
✅ **No REST APIs**: Uses TCP sockets as required  

## Project Structure

```
DiscountCodeServer/
├── Models/
│   ├── GenerateRequest.cs      # Request structure for code generation
│   ├── GenerateResponse.cs     # Response structure for generation
│   ├── UseCodeRequest.cs       # Request structure for code usage
│   └── UseCodeResponse.cs      # Response structure for usage
├── Services/
│   ├── DiscountCodeService.cs  # Core business logic
│   └── TcpServer.cs           # TCP server implementation
├── Program.cs                  # Main application entry point
├── TestClient.cs              # Example client for testing
└── DiscountCodeServer.csproj   # Project file
```

## Communication Protocol

The server uses a binary protocol over TCP with the following structure:

### Commands
- `1` - Generate discount codes
- `2` - Use a discount code
- `3` - Get statistics

### Generate Request Format
```csharp
struct GenerateRequest {
    ushort Count;   // Number of codes to generate
    byte Length;    // Length of each code (7-8)
}
```

### Generate Response Format
```csharp
struct GenerateResponse {
    bool Result;    // Success/failure
}
```

### Use Code Request Format
```csharp
struct UseCodeRequest {
    string Code[8]; // 8-character discount code
}
```

### Use Code Response Format
```csharp
struct UseCodeResponse {
    byte Result;    // 0=Success, 1=Not found, 2=Already used
}
```

## How to Run

### Prerequisites
- .NET 8.0 SDK or Runtime
- Windows, macOS, or Linux

### Building and Running

1. **Clone or download the project files**

2. **Navigate to the project directory**:
   ```bash
   cd DiscountCodeServer
   ```

3. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

4. **Build the project**:
   ```bash
   dotnet build
   ```

5. **Run the server**:
   ```bash
   dotnet run
   ```

   The server will start on port 8888 by default. You can specify a custom port:
   ```bash
   dotnet run 9999
   ```

6. **Stop the server**: Press `Ctrl+C` for graceful shutdown

### Testing the Server

The project includes a built-in test client that demonstrates how to connect to the server. To test the server:

1. **Start the server** in one terminal:
   ```bash
   dotnet run
   ```

2. **Run the test client** in another terminal:
   ```bash
   dotnet run test
   ```

The test client will:
- Generate some discount codes
- Test code usage (will show "Code not found" since we don't know the actual generated codes)
- Demonstrate the communication protocol

You can also use any TCP client to test the functionality by sending the appropriate binary protocol messages.

## Design Decisions

### 1. **TCP Sockets Instead of REST APIs**
- **Reason**: Explicitly forbidden in requirements
- **Implementation**: Binary protocol over TCP for efficient communication
- **Benefits**: Lower overhead, better performance for high-frequency operations

### 2. **JSON File Persistence**
- **Reason**: Simple, human-readable storage that persists between restarts
- **Alternative Considered**: Database (SQLite, SQL Server)
- **Benefits**: No external dependencies, easy to inspect and backup

### 3. **ConcurrentDictionary for Thread Safety**
- **Reason**: Server handles multiple concurrent requests
- **Implementation**: Thread-safe collections for generated and used codes
- **Benefits**: No explicit locking needed for read operations, high performance

### 4. **StructLayout for Binary Protocol**
- **Reason**: Efficient binary serialization for network communication
- **Implementation**: `[StructLayout(LayoutKind.Sequential, Pack = 1)]`
- **Benefits**: Predictable memory layout, fast serialization/deserialization

### 5. **Async/Await Pattern**
- **Reason**: Non-blocking I/O for better scalability
- **Implementation**: All network operations are asynchronous
- **Benefits**: Better resource utilization, handles more concurrent clients

### 6. **Command-Based Protocol**
- **Reason**: Extensible design for future features
- **Implementation**: Single byte command followed by request data
- **Benefits**: Easy to add new operations without breaking existing clients

### 7. **Graceful Shutdown**
- **Reason**: Proper resource cleanup and data persistence
- **Implementation**: Signal handling and cancellation tokens
- **Benefits**: Prevents data corruption, ensures all codes are saved

## Error Handling

The server includes comprehensive error handling for:
- Invalid request parameters (count > 2000, length < 7 or > 8)
- Network communication errors
- File I/O errors during persistence
- Client disconnections
- Invalid commands

## Performance Considerations

- **Memory Efficient**: Uses `ConcurrentDictionary` for O(1) lookups
- **Network Efficient**: Binary protocol minimizes data transfer
- **Scalable**: Async I/O allows handling many concurrent clients
- **Persistent**: Automatic saving ensures no data loss

## Future Enhancements

- Database backend for better scalability
- Authentication and authorization
- Code expiration dates
- Usage analytics and reporting
- Load balancing support
- Docker containerization

## Troubleshooting

### Common Issues

1. **Port already in use**: Change the port number when starting the server
2. **Permission denied**: Ensure you have write permissions for the current directory (for JSON file)
3. **Connection refused**: Verify the server is running and the port is correct

### Logs

The server provides detailed console output for:
- Server startup/shutdown
- Client connections/disconnections
- Request processing
- Error conditions

## Author Information

**Author:** Carl Nathan Mier  
**Email:** carlnathanmier@gmail.com  
**Date:** August 25, 2025

## License

This project is created as a coding task implementation. Feel free to use and modify as needed.
