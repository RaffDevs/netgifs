namespace NetGifs.Domain.Models;

public abstract class NetGifsError
{
    protected abstract string Message { get; }

    public override string ToString()
    {
        return Message;
    }
}