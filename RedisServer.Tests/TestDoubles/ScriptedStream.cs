using System.Diagnostics;

namespace RedisServer.Tests.TestDoubles;

internal class ScriptedStream : Stream
{
    public override bool CanRead => true;

    public override bool CanSeek => false;

    public override bool CanWrite => true;

    public override long Length => throw new NotImplementedException();

    public override long Position { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
    private readonly IReadOnlyList<ReadStep> _readSteps;
    private readonly Exception? _writeError;
    public bool IsDisposed { get; private set; } = false;
    private int _readStepPosition = -1;
    private int _chunkPosition = 0;

    public ScriptedStream(List<ReadStep> readSteps, Exception? writeError = null)
    {
        _readSteps = readSteps;
        _writeError = writeError;
    }

    protected override void Dispose(bool disposing)
    {
        IsDisposed = true;
        base.Dispose(disposing);
    }
    public override void Flush() {}

    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException();
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (_readStepPosition >= _readSteps.Count)
        {
            return ValueTask.FromResult(0);
        }
        else
        {
            ReadStep step = _readSteps[_readStepPosition];
            switch (step)
            {
                case Chunk chunk:
                    int remainingBytesInChunk = chunk.Bytes.Length - _chunkPosition;
                    int count = Math.Min(remainingBytesInChunk, buffer.Length);
                    chunk.Bytes.AsSpan(_chunkPosition, count).CopyTo(buffer.Span);
                    _chunkPosition = count < remainingBytesInChunk ? _chunkPosition + count : 0;
                    if (_chunkPosition == 0) _readStepPosition++;
                    return ValueTask.FromResult(count);
                case Fail fail:
                    _readStepPosition++;
                    throw fail.Error;
                default: throw new UnreachableException();
            }
        }
    }

    public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        if (_writeError is not null)
        {
            throw _writeError;
        }
        else
        {
            
        }
    } 

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotImplementedException();
    }

    public override void SetLength(long value)
    {
        throw new NotImplementedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException();
    }
}