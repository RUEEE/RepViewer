using System.Runtime.InteropServices;

namespace RepViewer.Core;

internal static class StructValueFormatter
{
    public static object FormatFixedBuffer(byte[] bytes, Type elementType)
    {
        if (elementType == typeof(sbyte)) return MemoryMarshal.Cast<byte, sbyte>(bytes).ToArray();
        if (elementType == typeof(short)) return MemoryMarshal.Cast<byte, short>(bytes).ToArray();
        if (elementType == typeof(ushort)) return MemoryMarshal.Cast<byte, ushort>(bytes).ToArray();
        if (elementType == typeof(int)) return MemoryMarshal.Cast<byte, int>(bytes).ToArray();
        if (elementType == typeof(uint)) return MemoryMarshal.Cast<byte, uint>(bytes).ToArray();
        if (elementType == typeof(long)) return MemoryMarshal.Cast<byte, long>(bytes).ToArray();
        if (elementType == typeof(ulong)) return MemoryMarshal.Cast<byte, ulong>(bytes).ToArray();
        if (elementType == typeof(float)) return MemoryMarshal.Cast<byte, float>(bytes).ToArray();
        if (elementType == typeof(double)) return MemoryMarshal.Cast<byte, double>(bytes).ToArray();
        return bytes;
    }
}
