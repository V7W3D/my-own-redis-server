using System.Diagnostics;

namespace RedisServer.Tests.TestDoubles;

internal sealed class ScriptedStream : Stream
{
    private readonly IReadOnlyList<ReadStep> _readSteps;
    private readonly Exception? _writeError;
    private readonly List<byte> _writtenBytes = [];
    private int _readStepPosition;
    private int _chunkPosition;

    public ScriptedStream(IReadOnlyList<ReadStep> readSteps, Exception? writeError = null)
    {
        _readSteps = readSteps;
        _writeError = writeError;
    }

    public bool IsDisposed { get; private set; }
    public byte[] WrittenBytes => _writtenBytes.ToArray();

    public override bool CanRead => true;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    public override int Read(byte[] buffer, int offset, int count)
    {
        Memory<byte> view = buffer.AsMemory(offset, count);
        // Safe only because ReadAsync always returns an already-completed ValueTask.
        return ReadAsync(view).GetAwaiter().GetResult();
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (_readStepPosition >= _readSteps.Count)
            return ValueTask.FromResult(0);

        switch (_readSteps[_readStepPosition])
        {
            case Chunk { Bytes.Length: 0 }:
                _readStepPosition = _readSteps.Count;
                return ValueTask.FromResult(0);

            case Chunk chunk:
                int remainingBytesInChunk = chunk.Bytes.Length - _chunkPosition;
                int count = Math.Min(remainingBytesInChunk, buffer.Length);
                chunk.Bytes.AsSpan(_chunkPosition, count).CopyTo(buffer.Span);
                _chunkPosition = count < remainingBytesInChunk ? _chunkPosition + count : 0;
                if (count > 0 && _chunkPosition == 0) _readStepPosition++;
                return ValueTask.FromResult(count);

            case Fail fail:
                _readStepPosition = _readSteps.Count;
                throw fail.Error;

            default:
                throw new UnreachableException();
        }
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        Memory<byte> view = buffer.AsMemory(offset, count);
        // Safe only because WriteAsync always returns an already-completed ValueTask.
        WriteAsync(view).GetAwaiter().GetResult();
    }

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (_writeError is not null)
            throw _writeError;

        _writtenBytes.AddRange(buffer.Span);
        return ValueTask.CompletedTask;
    }

    public override void Flush() { }

    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    public override void SetLength(long value) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;
        base.Dispose(disposing);
    }
}