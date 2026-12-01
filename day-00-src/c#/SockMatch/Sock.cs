namespace SockMatch;

public record Sock(int Size, string Color, string Material, string Pattern, int Warmth)
{
    public bool Match(Sock sock) 
        => Pattern == sock.Pattern 
           && Color == sock.Color 
           & Material == sock.Material 
           && Size == sock.Size 
           && Warmth == sock.Warmth;
}
