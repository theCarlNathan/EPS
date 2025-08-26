# Usage Guide - Discount Code Server

## Quick Start

### 1. Start the Server

Open a terminal/command prompt and navigate to the project directory:

```bash
cd DiscountCodeServer
```

Start the server:
```bash
dotnet run
```

The server will start on port 8888 and display:
```
=== Discount Code Server ===
This server generates and manages discount codes
Press Ctrl+C to stop the server

To run as a test client, use: dotnet run test

Discount Code Server started on port 8888
Waiting for client connections...
```

### 2. Test the Server

Open another terminal/command prompt in the same directory and run:

```bash
dotnet run test
```

This will run the built-in test client that:
- Connects to the server
- Generates some discount codes
- Tests code usage functionality
- Demonstrates the communication protocol

## What the Test Client Does

The test client performs these operations:

1. **Generate Codes**: Requests the server to generate 5 codes of length 8
2. **Generate More Codes**: Requests 3 codes of length 7
3. **Test Invalid Code**: Tries to use a non-existent code (should return "Code not found")
4. **Test Valid-Looking Code**: Tries to use "ABCD1234" (will fail since it wasn't actually generated)

## Expected Output

When you run the test client, you should see output like:

```
=== Discount Code Server Test Client ===
This program tests the discount code server functionality

Test 1: Generating 5 codes of length 8...
Generate result: Success

Test 2: Generating 3 codes of length 7...
Generate result: Success

Test 3: Trying to use a non-existent code...
Use result: Code not found

Test 4: Trying to use a valid-looking code...
Use result: Code not found

Note: To test code usage, you would need to:
1. Generate codes and capture the actual codes
2. Use those specific codes to test the usage functionality
3. Try using the same code twice to test the 'already used' scenario

Test completed. Press any key to exit...
```

## Server Logs

While the test client is running, you should see logs in the server terminal like:

```
Client connected: 127.0.0.1:xxxxx
Generate request: Count=5, Length=8
Generated 5 codes successfully
Generate request: Count=3, Length=7
Generated 3 codes successfully
Use code request: Code=INVALID
Use code result: Code not found
Use code request: Code=ABCD1234
Use code result: Code not found
Client disconnected: 127.0.0.1:xxxxx
```

## Using the TestClient Class

If you want to create your own test program, you can use the `TestClient` class:

```csharp
using DiscountCodeServer;

var client = new TestClient();

// Generate codes
bool success = await client.GenerateCodesAsync(10, 8);

// Use a code
byte result = await client.UseCodeAsync("ABCD1234");
// result: 0 = Success, 1 = Code not found, 2 = Code already used
```

## Troubleshooting

### Connection Refused
- Make sure the server is running first
- Check that port 8888 is not blocked by firewall
- Verify you're running both commands from the same directory

### Build Errors
- Make sure you have .NET 8.0 SDK installed
- Run `dotnet restore` to restore dependencies
- Run `dotnet build` to check for compilation errors

### Permission Errors
- Ensure you have write permissions in the current directory (for the JSON data file)
- Try running as administrator if needed

## Advanced Testing

For more advanced testing, you can:

1. **Modify the test client** to capture generated codes
2. **Use a TCP client tool** like netcat or telnet
3. **Create your own client** using the protocol specification
4. **Test concurrent connections** by running multiple test clients

## Protocol Details

The server uses a binary protocol over TCP:

- **Command 1**: Generate codes
- **Command 2**: Use code  
- **Command 3**: Get statistics

See the main README.md for detailed protocol specifications.

---

**Author:** Carl Nathan Mier  
**Email:** carlnathanmier@gmail.com  
**Date:** August 25, 2025

