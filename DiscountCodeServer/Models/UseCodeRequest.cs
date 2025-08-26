using System.Runtime.InteropServices;

namespace DiscountCodeServer.Models;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct UseCodeRequest
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 8)]
    public string Code;  // The discount code to be used (8 characters)
}



