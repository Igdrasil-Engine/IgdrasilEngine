using System.Text;
using IgdrasilLogging.Engine.Logging;

namespace IgdrasilEngine.Engine.Runtime.GPU;

/// <summary>
/// Управляет GPU debug-буфером и автоматически сливает его содержимое в ILogger.
/// </summary>
internal sealed class KernelDebugSession : IDisposable
{
    private readonly CommandQueue _queue;
    private readonly ILogger _logger;
    private readonly int[] _countHostBuffer = [0];
    private readonly byte[] _messagesHostBuffer;
    private bool _disposed;

    public uint MaxMessages { get; }
    public uint MessageBytes { get; }
    public MemoryObject<int> CountBuffer { get; }
    public MemoryObject<byte> MessageBuffer { get; }

    public KernelDebugSession(CommandQueue queue, ILogger logger, uint maxMessages, uint messageBytes)
    {
        if (maxMessages == 0)
            throw new ArgumentOutOfRangeException(nameof(maxMessages), "Debug buffer must contain at least one message slot.");
        if (messageBytes < 8)
            throw new ArgumentOutOfRangeException(nameof(messageBytes), "Debug message slot must be at least 8 bytes.");

        _queue = queue;
        _logger = logger;
        MaxMessages = maxMessages;
        MessageBytes = messageBytes;
        _messagesHostBuffer = new byte[checked((int)(maxMessages * messageBytes))];
        CountBuffer = new MemoryObject<int>(queue.Device.Context, 1, Silk.NET.OpenCL.MemFlags.ReadWrite);
        MessageBuffer = new MemoryObject<byte>(queue.Device.Context, maxMessages * messageBytes, Silk.NET.OpenCL.MemFlags.ReadWrite);
        Reset();
    }

    public void Reset()
    {
        ThrowIfDisposed();
        Array.Clear(_countHostBuffer);
        Array.Clear(_messagesHostBuffer);
        CountBuffer.Write(_queue, 0, _countHostBuffer);
        MessageBuffer.Write(_queue, 0, _messagesHostBuffer);
    }

    public void FlushToLogger()
    {
        ThrowIfDisposed();
        CountBuffer.Read(_queue, 0, _countHostBuffer);
        var messageCount = Math.Clamp(_countHostBuffer[0], 0, checked((int)MaxMessages));
        if (messageCount <= 0)
            return;

        MessageBuffer.Read(_queue, 0, _messagesHostBuffer);

        for (var i = 0; i < messageCount; i++)
        {
            var offset = checked(i * (int)MessageBytes);
            var length = 0;
            while (length < MessageBytes && _messagesHostBuffer[offset + length] != 0)
                length++;

            if (length == 0)
                continue;

            var message = Encoding.UTF8.GetString(_messagesHostBuffer, offset, length);
            _logger.Debug(message);
        }

        Reset();
    }

    private void ThrowIfDisposed() => ObjectDisposedException.ThrowIf(_disposed, nameof(KernelDebugSession));

    public void Dispose()
    {
        if (_disposed)
            return;

        CountBuffer.Dispose();
        MessageBuffer.Dispose();
        _disposed = true;
    }
}
