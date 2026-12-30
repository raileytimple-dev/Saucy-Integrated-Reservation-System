using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace SaucyMVC.Data;

public static class DatabaseSchema
{
    /// <summary>
    /// Creates the database and Saucy's tables when they are missing. EnsureCreated alone skips every
    /// table if the database already holds any other table, and Neon projects start with their own
    /// tables in a separate "neon_auth" schema.
    /// </summary>
    public static async Task EnsureCreatedAsync(SaucyDbContext db)
    {
        if (await db.Database.EnsureCreatedAsync() || !db.Database.IsNpgsql()) return;

        var hasSaucyTables = await db.Database
            .SqlQueryRaw<bool>("""SELECT to_regclass('"Users"') IS NOT NULL AS "Value" """)
            .SingleAsync();
        if (!hasSaucyTables)
            await db.GetService<IRelationalDatabaseCreator>().CreateTablesAsync();
    }
}
