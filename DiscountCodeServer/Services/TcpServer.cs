using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using DiscountCodeServer.Models;

namespace DiscountCodeServer.Services;

/// <summary>
/// TCP server implementation for handling discount code requests.
/// Author: Carl Nathan Mier (carlnathanmier@gmail.com)
/// Date: August 25, 2025
/// </summary>

public class TcpServer
{
    private readonly TcpListener _listener;
    private readonly DiscountCodeService _discountCodeService;
    private readonly int _port;
    private bool _isRunning;

    public TcpServer(int port = 8888)
    {
        _port = port;
        _listener = new TcpListener(IPAddress.Any, port);
        _discountCodeService = new DiscountCodeService();
    }

    public async Task StartAsync()
    {
        try
        {
            _listener.Start();
            _isRunning = true;
            
            Console.WriteLine($"Discount Code Server started on port {_port}");
            Console.WriteLine("Waiting for client connections...");

            while (_isRunning)
            {
                var client = await _listener.AcceptTcpClientAsync();
                _ = HandleClientAsync(client);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Server error: {ex.Message}");
        }
        finally
        {
            _listener.Stop();
        }
    }

    public void Stop()
    {
        _isRunning = false;
        _listener.Stop();
    }

    private async Task HandleClientAsync(TcpClient client)
    {
        var clientEndPoint = client.Client.RemoteEndPoint;
        Console.WriteLine($"Client connected: {clientEndPoint}");

        try
        {
            using var stream = client.GetStream();
            
            while (client.Connected)
            {
                // Read command type (1 byte)
                var commandBuffer = new byte[1];
                var bytesRead = await stream.ReadAsync(commandBuffer, 0, 1);
                
                if (bytesRead == 0)
                {
                    break; // Client disconnected
                }

                var command = commandBuffer[0];
                
                switch (command)
                {
                    case 1: // Generate codes
                        await HandleGenerateRequestAsync(stream);
                        break;
                    case 2: // Use code
                        await HandleUseCodeRequestAsync(stream);
                        break;
                    case 3: // Get statistics
                        await HandleStatisticsRequestAsync(stream);
                        break;
                    default:
                        Console.WriteLine($"Unknown command: {command}");
                        break;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling client {clientEndPoint}: {ex.Message}");
        }
        finally
        {
            client.Close();
            Console.WriteLine($"Client disconnected: {clientEndPoint}");
        }
    }

    private async Task HandleGenerateRequestAsync(NetworkStream stream)
    {
        try
        {
            // Read GenerateRequest struct
            var requestSize = Marshal.SizeOf<GenerateRequest>();
            var requestBuffer = new byte[requestSize];
            await stream.ReadAsync(requestBuffer, 0, requestSize);

            var request = ByteArrayToStruct<GenerateRequest>(requestBuffer);
            
            Console.WriteLine($"Generate request: Count={request.Count}, Length={request.Length}");

            var response = new GenerateResponse();
            
            try
            {
                var codes = _discountCodeService.GenerateCodes(request.Count, request.Length);
                response.Result = true;
                Console.WriteLine($"Generated {codes.Count} codes successfully");
            }
            catch (ArgumentException ex)
            {
                response.Result = false;
                Console.WriteLine($"Generate failed: {ex.Message}");
            }

            // Send response
            var responseBuffer = StructToByteArray(response);
            await stream.WriteAsync(responseBuffer, 0, responseBuffer.Length);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling generate request: {ex.Message}");
        }
    }

    private async Task HandleUseCodeRequestAsync(NetworkStream stream)
    {
        try
        {
            // Read UseCodeRequest struct
            var requestSize = Marshal.SizeOf<UseCodeRequest>();
            var requestBuffer = new byte[requestSize];
            await stream.ReadAsync(requestBuffer, 0, requestSize);

            var request = ByteArrayToStruct<UseCodeRequest>(requestBuffer);
            
            Console.WriteLine($"Use code request: Code={request.Code}");

            var result = _discountCodeService.UseCode(request.Code);
            var response = new UseCodeResponse { Result = result };

            // Send response
            var responseBuffer = StructToByteArray(response);
            await stream.WriteAsync(responseBuffer, 0, responseBuffer.Length);

            var resultMessage = result switch
            {
                0 => "Success",
                1 => "Code not found",
                2 => "Code already used",
                _ => "Unknown result"
            };
            
            Console.WriteLine($"Use code result: {resultMessage}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling use code request: {ex.Message}");
        }
    }

    private async Task HandleStatisticsRequestAsync(NetworkStream stream)
    {
        try
        {
            var stats = _discountCodeService.GetStatistics();
            var response = new { Generated = stats.Generated, Used = stats.Used };
            
            Console.WriteLine($"Statistics request: Generated={stats.Generated}, Used={stats.Used}");
            
            // Send simple response (you can extend this as needed)
            var responseBuffer = new byte[] { 0 }; // Success
            await stream.WriteAsync(responseBuffer, 0, responseBuffer.Length);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error handling statistics request: {ex.Message}");
        }
    }

    private static T ByteArrayToStruct<T>(byte[] bytes) where T : struct
    {
        var handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try
        {
            return Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());
        }
        finally
        {
            handle.Free();
        }
    }

    private static byte[] StructToByteArray<T>(T structure) where T : struct
    {
        var size = Marshal.SizeOf<T>();
        var bytes = new byte[size];
        var handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);
        try
        {
            Marshal.StructureToPtr(structure, handle.AddrOfPinnedObject(), false);
            return bytes;
        }
        finally
        {
            handle.Free();
        }
    }
}

