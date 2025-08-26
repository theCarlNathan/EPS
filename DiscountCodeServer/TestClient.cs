using System.Net.Sockets;
using System.Runtime.InteropServices;
using DiscountCodeServer.Models;

namespace DiscountCodeServer;

/// <summary>
/// Test client for demonstrating and testing the discount code server functionality.
/// Author: Carl Nathan Mier (carlnathanmier@gmail.com)
/// Date: August 25, 2025
/// </summary>

public class TestClient
{
    private readonly string _serverAddress;
    private readonly int _port;

    public TestClient(string serverAddress = "localhost", int port = 8888)
    {
        _serverAddress = serverAddress;
        _port = port;
    }

    public async Task<bool> GenerateCodesAsync(ushort count, byte length)
    {
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(_serverAddress, _port);
            using var stream = client.GetStream();

            // Send command: Generate codes (1)
            await stream.WriteAsync(new byte[] { 1 }, 0, 1);

            // Send GenerateRequest
            var request = new GenerateRequest { Count = count, Length = length };
            var requestBuffer = StructToByteArray(request);
            await stream.WriteAsync(requestBuffer, 0, requestBuffer.Length);

            // Read response
            var responseSize = Marshal.SizeOf<GenerateResponse>();
            var responseBuffer = new byte[responseSize];
            await stream.ReadAsync(responseBuffer, 0, responseSize);

            var response = ByteArrayToStruct<GenerateResponse>(responseBuffer);
            return response.Result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generating codes: {ex.Message}");
            return false;
        }
    }

    public async Task<byte> UseCodeAsync(string code)
    {
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(_serverAddress, _port);
            using var stream = client.GetStream();

            // Send command: Use code (2)
            await stream.WriteAsync(new byte[] { 2 }, 0, 1);

            // Send UseCodeRequest
            var request = new UseCodeRequest { Code = code.PadRight(8, '\0') };
            var requestBuffer = StructToByteArray(request);
            await stream.WriteAsync(requestBuffer, 0, requestBuffer.Length);

            // Read response
            var responseSize = Marshal.SizeOf<UseCodeResponse>();
            var responseBuffer = new byte[responseSize];
            await stream.ReadAsync(responseBuffer, 0, responseSize);

            var response = ByteArrayToStruct<UseCodeResponse>(responseBuffer);
            return response.Result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error using code: {ex.Message}");
            return 1; // Code not found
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

