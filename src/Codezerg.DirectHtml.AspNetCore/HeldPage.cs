using System.Buffers;
using System.IO.Pipelines;
using Microsoft.AspNetCore.Http;

namespace Codezerg.DirectHtml;

/// <summary>
/// Stands between a page and the response, and holds the page back until it is flushed. So an exception halfway still becomes an
/// error page, and a page that never flushes gets a Content-Length.
/// </summary>
internal sealed class HeldPage(HttpResponse response) : PipeWriter
{
    // Not smaller, once a page is long: Brotli as ASP.NET Core sets it compresses each piece by itself, and with pieces of 4 KB a
    // page came out 28% larger. Not larger either, because .NET rarely cleans up arrays over 85 KB.
    private const int PieceSize = 64 * 1024;

    private readonly Queue<ArraySegment<byte>> _full = new();
    private byte[] _piece = [];
    private int _used;
    private bool _sent;

    /// <summary>The page has ended, so the next flush sends all there will be.</summary>
    public bool IsComplete { get; set; }

    public override void Advance(int bytes) => _used += bytes;

    public override Span<byte> GetSpan(int sizeHint = 0) => GetMemory(sizeHint).Span;

    public override Memory<byte> GetMemory(int sizeHint = 0)
    {
        sizeHint = Math.Max(sizeHint, 1);
        if (sizeHint > _piece.Length - _used)
        {
            // The first piece grows, so a short page takes little. From there on they are all full size.
            bool grow = _used + sizeHint <= PieceSize;
            var next = ArrayPool<byte>.Shared.Rent(grow ? Math.Clamp(Math.Max(_piece.Length * 2, _used + sizeHint), 8 * 1024, PieceSize) : Math.Max(PieceSize, sizeHint));
            if (grow)
            {
                _piece.AsSpan(0, _used).CopyTo(next);
                Return(_piece);
            }
            else
            {
                _full.Enqueue(new(_piece, 0, _used));
                _used = 0;
            }
            _piece = next;
        }
        return _piece.AsMemory(_used);
    }

    public override async ValueTask<FlushResult> FlushAsync(CancellationToken cancellationToken = default)
    {
        if (IsComplete && !_sent && !response.HasStarted)
        {
            long length = _used + _full.Sum(piece => (long)piece.Count);
            if (response.StatusCode is 204 or 205 or 304)
            {
                if (length > 0)
                    throw new InvalidOperationException($"A response with status {response.StatusCode} has no body, so it can't have a page. Use another status code, or Results.StatusCode({response.StatusCode}).");
                response.ContentType = null;
                return default;
            }

            response.ContentLength = length;
            // The headers first: if something fails there, the page hasn't been handed over yet, and an error page can still be sent.
            await response.StartAsync(cancellationToken);
        }

        // From here on it is on its way: what the response has been given is sent sooner or later, even after an error page.
        _sent = true;
        var body = response.BodyWriter;
        while (_full.TryDequeue(out var piece))
        {
            Give(body, piece);
            Return(piece.Array!);
        }
        Give(body, _piece.AsSpan(0, _used));
        _used = 0;
        return await body.FlushAsync(cancellationToken);
    }

    // In one piece, which PipeWriter's own Write doesn't promise.
    private static void Give(PipeWriter body, ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length == 0)
            return;
        bytes.CopyTo(body.GetSpan(bytes.Length));
        body.Advance(bytes.Length);
    }

    public override void CancelPendingFlush() => response.BodyWriter.CancelPendingFlush();

    /// <summary>Gives the memory back. What hasn't been flushed is dropped.</summary>
    public override void Complete(Exception? exception = null)
    {
        while (_full.TryDequeue(out var piece))
            Return(piece.Array!);
        Return(_piece);
        _piece = [];
        _used = 0;
    }

    private static void Return(byte[] piece)
    {
        if (piece.Length > 0)
            ArrayPool<byte>.Shared.Return(piece);
    }
}
