namespace ShiftRun.Save
{
    /// <summary>Minimal key/value persistence contract so the storage backend can be replaced later.</summary>
    public interface ISaveService
    {
        float GetFloat(string key, float defaultValue);
        int GetInt(string key, int defaultValue);
        string GetString(string key, string defaultValue);
        void SetFloat(string key, float value);
        void SetInt(string key, int value);
        void SetString(string key, string value);
        bool HasKey(string key);
        void Save();
    }
}
