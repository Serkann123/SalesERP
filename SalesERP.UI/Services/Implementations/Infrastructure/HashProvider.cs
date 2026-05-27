using HashidsNet;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class HashProvider : IHashProvider
    {
        private readonly Hashids _hashids;
        private const string Salt = "SalesERP_Gizli_Salt_Anahtari_123!";
        private const int MinHashLength = 8;

        public HashProvider()
        {
            _hashids = new Hashids(Salt, MinHashLength);
        }

        public string Encode(int id)
        {
            return _hashids.Encode(id);
        }

        public int Decode(string hash)
        {
            if (string.IsNullOrEmpty(hash))
                return 0;

            var decoded = _hashids.Decode(hash);
            return decoded.Length > 0 ? decoded[0] : 0;
        }
    }
}
