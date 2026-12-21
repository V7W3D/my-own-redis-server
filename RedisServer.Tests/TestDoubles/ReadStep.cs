namespace RedisServer.Tests.TestDoubles;

internal abstract record ReadStep;
internal sealed record Chunk(byte[] Bytes) : ReadStep;
internal sealed record Fail(Exception Error) : ReadStep;