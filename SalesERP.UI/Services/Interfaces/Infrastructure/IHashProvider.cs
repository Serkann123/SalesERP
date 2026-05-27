namespace SalesERP.UI.Services.Interfaces.Infrastructure
{
    public interface IHashProvider
    {
        string Encode(int id);
        int Decode(string hash);
    }
}
