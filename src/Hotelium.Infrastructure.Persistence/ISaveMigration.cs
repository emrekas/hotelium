using Newtonsoft.Json.Linq;

namespace Hotelium.Infrastructure.Persistence
{
    public interface ISaveMigration
    {
        int FromVersion { get; }
        int ToVersion { get; }
        JObject Migrate(JObject rootEnvelope);
    }
}
