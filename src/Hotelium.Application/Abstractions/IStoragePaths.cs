namespace Hotelium.Application.Abstractions
{
    public interface IStoragePaths
    {
        string DataRoot { get; }
        string SavesDirectory { get; }
        string PropertyCacheDirectory { get; }
        string ConfigFilePath { get; }
        string LogsDirectory { get; }
    }
}
