
public static class CacheKeyHelper<T>
{
    private const string AppPrefix = "HRM_v1_";

    public static string GetById(int Id) =>
        $"{AppPrefix}{typeof(T).Name}_Single_{Id}";

    public static string GetAll() =>
        $"{AppPrefix}{typeof(T).Name}_All";

    public static string GetAllByCompany(int CompanyId) =>
        $"{AppPrefix}{typeof(T).Name}_Company_{CompanyId}";

    public static string Custom(string suffix) =>
        $"{AppPrefix}{typeof(T).Name}_{suffix}";
}

