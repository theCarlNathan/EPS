using System.Runtime.InteropServices;

namespace DiscountCodeServer.Models;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct UseCodeResponse
{
    public byte Result;  // Request result code (outcome of usage attempt)
}



