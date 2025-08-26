using System.Runtime.InteropServices;

namespace DiscountCodeServer.Models;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct GenerateResponse
{
    public bool Result;  // Request result (success/failure)
}



