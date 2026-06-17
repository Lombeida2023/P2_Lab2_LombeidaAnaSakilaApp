using NpgsqlTypes;

namespace SakilaApp.Models;

public enum MpaaRating
{
    [PgName("G")]
    G,
    [PgName("PG")]
    PG,
    [PgName("PG-13")]
    PG13,
    [PgName("R")]
    R,
    [PgName("NC-17")]
    NC17
}
