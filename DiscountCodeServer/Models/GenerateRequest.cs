using System.Runtime.InteropServices;

namespace DiscountCodeServer.Models;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct GenerateRequest
{
    public ushort Count;  // Number of codes to generate
    public byte Length;   // Length of the code (7-8 characters)
}



