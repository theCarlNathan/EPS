using DiscountCodeServer.Services;

namespace DiscountCodeServer;

/*
 * Discount Code Server
 * Author: Carl Nathan Mier
 * Email: carlnathanmier@gmail.com
 * Date: August 25, 2025
 * 
 * A TCP server for generating and managing discount codes with persistence
 * and concurrent request handling capabilities.
 */

class Program
{
    private static TcpServer? _server;
    private static readonly CancellationTokenSource _cancellationTokenSource = new();

    static async Task Main(string[] args)
    {
        // Check if we should run as a test client
        if (args.Length > 0 && args[0].ToLower() == "test")
        {
            await RunTestClient();
            return;
        }

        Console.WriteLine("=== Discount Code Server ===");
        Console.WriteLine("This server generates and manages discount codes");
        Console.WriteLine("Press Ctrl+C to stop the server");
        Console.WriteLine();
        Console.WriteLine("To run as a test client, use: dotnet run test");
        Console.WriteLine();

        // Set up graceful shutdown
        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            _cancellationTokenSource.Cancel();
            Console.WriteLine("\nShutting down server...");
        };

        try
        {
            var port = 8888;
            if (args.Length > 0 && int.TryParse(args[0], out var customPort))
            {
                port = customPort;
            }

            _server = new TcpServer(port);
            
            // Start the server
            var serverTask = _server.StartAsync();
            
            // Wait for cancellation
            await Task.Delay(Timeout.Infinite, _cancellationTokenSource.Token);
        }
        catch (OperationCanceledException)
        {
            // Expected when Ctrl+C is pressed
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            _server?.Stop();
            Console.WriteLine("Server stopped.");
        }
    }

    private static async Task RunTestClient()
    {
        Console.WriteLine("=== Discount Code Server Test Client ===");
        Console.WriteLine("This program tests the discount code server functionality");
        Console.WriteLine();

        var client = new TestClient();

        try
        {
            // Test 1: Generate some codes
            Console.WriteLine("Test 1: Generating 5 codes of length 8...");
            var generateResult = await client.GenerateCodesAsync(5, 8);
            Console.WriteLine($"Generate result: {(generateResult ? "Success" : "Failed")}");
            Console.WriteLine();

            // Test 2: Generate more codes with different length
            Console.WriteLine("Test 2: Generating 3 codes of length 7...");
            var generateResult2 = await client.GenerateCodesAsync(3, 7);
            Console.WriteLine($"Generate result: {(generateResult2 ? "Success" : "Failed")}");
            Console.WriteLine();

            // Test 3: Try to use a non-existent code
            Console.WriteLine("Test 3: Trying to use a non-existent code...");
            var useResult1 = await client.UseCodeAsync("INVALID");
            Console.WriteLine($"Use result: {GetUseResultMessage(useResult1)}");
            Console.WriteLine();

            // Test 4: Try to use a valid-looking code (this will fail since we don't know the actual generated codes)
            Console.WriteLine("Test 4: Trying to use a valid-looking code...");
            var useResult2 = await client.UseCodeAsync("ABCD1234");
            Console.WriteLine($"Use result: {GetUseResultMessage(useResult2)}");
            Console.WriteLine();

            // Note: In a real scenario, you would need to know the actual generated codes
            // to test usage. This is just a demonstration of the protocol.
            Console.WriteLine("Note: To test code usage, you would need to:");
            Console.WriteLine("1. Generate codes and capture the actual codes");
            Console.WriteLine("2. Use those specific codes to test the usage functionality");
            Console.WriteLine("3. Try using the same code twice to test the 'already used' scenario");

        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during testing: {ex.Message}");
        }

        Console.WriteLine("\nTest completed. Press any key to exit...");
        Console.ReadKey();
    }

    private static string GetUseResultMessage(byte result)
    {
        return result switch
        {
            0 => "Success",
            1 => "Code not found",
            2 => "Code already used",
            _ => "Unknown result"
        };
    }
}
