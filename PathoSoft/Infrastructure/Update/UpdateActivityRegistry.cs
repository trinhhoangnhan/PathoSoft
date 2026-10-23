// Version: v2026.10.20.2
using System;
using System.Threading;
namespace PathoSoft.Infrastructure.Update
{
    public static class UpdateActivityRegistry
    {
        private static int count;
        public static bool IsClosingForUpdate { get; internal set; }
        public static bool IsBusy => Volatile.Read(ref count) > 0;//|| ImageStorageService.HasActiveImageWrites;
        public static IDisposable Begin()
        { Interlocked.Increment(ref count); return new Lease(); }
        private sealed class Lease : IDisposable
        { private int released; public void Dispose() { if (Interlocked.Exchange(ref released, 1) == 0) Interlocked.Decrement(ref count); } }
    }
}
