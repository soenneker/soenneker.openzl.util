using System;

namespace Soenneker.OpenZl.Util.Native;

// The caller keeps the frame pinned for the full lifetime of this synchronous scope.
internal readonly unsafe ref struct FrameInfoHandle
{
    internal nint Value { get; }

    internal FrameInfoHandle(byte* frame, int length)
    {
        Value = NativeMethods.ZL_FrameInfo_create(frame, (nuint)length);
        if (Value is 0 or -1) throw new OpenZlException(10, "Invalid OpenZL frame header.");
    }

    public void Dispose() => NativeMethods.ZL_FrameInfo_free(Value);
}
