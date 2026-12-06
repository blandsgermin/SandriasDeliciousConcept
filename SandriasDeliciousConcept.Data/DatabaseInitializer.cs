using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace SandriasDeliciousConcept.Data;

public static class DatabaseInitializer
{
    public const string DatabaseName = "SandriasCommissaryDB";

    private static string Server =>
        Environment.GetEnvironmentVariable("SANDRIAS_SQL_SERVER") ?? @"(localdb)\MSSQLLocalDB";

    private static string Build(string database) => new SqlConnectionStringBuilder
    {
        DataSource = Server,
        InitialCatalog = database,
        IntegratedSecurity = true,
        TrustServerCertificate = true,
        ConnectTimeout = 60
    }.ConnectionString;

    public static string AppConnection => Build(DatabaseName);

    public static void EnsureCreated()
    {
        using (var master = new SqlConnection(Build("master")))
        {
            master.Open();
            using var cmd = new SqlCommand(
                $"IF DB_ID(N'{DatabaseName}') IS NULL CREATE DATABASE [{DatabaseName}];", master)
            { CommandTimeout = 120 };
            cmd.ExecuteNonQuery();
        }

        var asm = typeof(DatabaseInitializer).Assembly;
        var scripts = asm.GetManifestResourceNames()
        .Where(n => n.EndsWith(".sql", StringComparison.OrdinalIgnoreCase))
        .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
        .ToList();

        if (scripts.Count == 0)
            throw new InvalidOperationException("No SQL scripts are embedded in the Data project. Check Scripts\\*.sql in Data.csproj.");

        using var conn = new SqlConnection(AppConnection);
        conn.Open();

        foreach (var name in scripts)
        {
            using var stream = asm.GetManifestResourceStream(name)!;
            using var reader = new StreamReader(stream);
            var sql = reader.ReadToEnd();

            foreach (var batch in Regex.Split(sql, @"^\s*GO\s*$",
                         RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(batch)) continue;
                try
                {
                    using var cmd = new SqlCommand(batch, conn) { CommandTimeout = 120 };
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    int i = name.IndexOf(".Scripts.", StringComparison.Ordinal);
                    var shortName = i >= 0 ? name[(i + 9)..] : name;
                    throw new InvalidOperationException($"Script '{shortName}' failed:\n{ex.Message}", ex);
                }
            }
        }
    }
}