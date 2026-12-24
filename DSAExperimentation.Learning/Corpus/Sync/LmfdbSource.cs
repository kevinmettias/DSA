using System.Text.Json;
using System.Text.Json.Serialization;

namespace DSAExperimentation.Learning.Corpus.Sync;

// LMFDB, the L-functions and modular forms database: which questions the sync asks it, and how its
// answers become records. Each question is one request that names the fields it needs. An answer holds at
// most a hundred records.
internal static class LmfdbSource
{
    internal const string Citation = "The LMFDB Collaboration, The L-functions and modular forms database, https://www.lmfdb.org";
    internal const string License = "CC BY-SA 4.0";

    // The cyclic groups of order 3, 4, 5 and 7, and the symmetric groups on 3, 4 and 5 things.
    internal static readonly IReadOnlyList<string> Groups = ["3.1", "4.1", "5.1", "7.1", "6.1", "24.12", "120.34"];

    private const string Api = "https://www.lmfdb.org/api/";
    private const int MostRecordsInAnAnswer = 100;
    private const string NoAnswerMessage = "LMFDB answered with something that is not a list of records.";

    private static readonly JsonSerializerOptions Options = new()
    {
        RespectNullableAnnotations = true,
        RespectRequiredConstructorParameters = true,
    };

    internal static Uri IsogenyClassesRequest { get; } = new(
        $"{Api}av_fq_isog/?g=i1&_sort=q&_fields=label,q,poly,is_supersingular,curve_counts,jacobian_count,curves&_format=json");

    internal static Uri CharactersRequest { get; } = new(
        $"{Api}gps_char/?group=py{Uri.EscapeDataString($"{{\"$in\":[{string.Join(',', Groups.Select(group => $"\"{group}\""))}]}}")}"
        + "&_fields=group,group_order,label,counter,cyclotomic_n,values&_format=json");

    // The classes come in the order of their fields. A full answer may stop in the middle of a field, so
    // its last field is left out.
    internal static IReadOnlyList<IsogenyClass> IsogenyClasses(string answer)
    {
        var classes = RecordsOf<IsogenyClassDto>(answer);
        var cut = classes.Count >= MostRecordsInAnAnswer ? classes.Max(record => record.FieldSize) : int.MaxValue;

        return
        [
            .. classes
                .Where(record => record.FieldSize < cut)
                .OrderBy(record => record.FieldSize)
                .ThenBy(record => record.PointCounts[0])
                .Select(record => new IsogenyClass(
                    record.Label,
                    record.FieldSize,
                    record.Polynomial,
                    record.IsSupersingular,
                    record.PointCounts,
                    record.CurveCount,
                    record.Curves)),
        ];
    }

    internal static IReadOnlyList<GroupCharacter> Characters(string answer) =>
    [
        .. RecordsOf<CharacterDto>(answer)
            .OrderBy(record => record.GroupOrder)
            .ThenBy(record => record.Group, StringComparer.Ordinal)
            .ThenBy(record => record.Counter)
            .Select(record => new GroupCharacter(
                record.Group,
                record.GroupOrder,
                record.Label,
                record.RootOrder,
                [.. record.Values.Select(value => (IReadOnlyList<CyclotomicTerm>)[.. value.Select(term => new CyclotomicTerm(term[0], term[1]))])])),
    ];

    private static IReadOnlyList<TDto> RecordsOf<TDto>(string answer)
    {
        var records = JsonSerializer.Deserialize<AnswerDto<TDto>>(answer, Options)?.Data;
        return records is { Count: > 0 } ? records : throw new InvalidOperationException(NoAnswerMessage);
    }

    private sealed record AnswerDto<TDto>([property: JsonPropertyName("data")] IReadOnlyList<TDto> Data);

    private sealed record IsogenyClassDto(
        [property: JsonPropertyName("label")] string Label,
        [property: JsonPropertyName("q")] int FieldSize,
        [property: JsonPropertyName("poly")] IReadOnlyList<int> Polynomial,
        [property: JsonPropertyName("is_supersingular")] bool IsSupersingular,
        [property: JsonPropertyName("curve_counts")] IReadOnlyList<long> PointCounts,
        [property: JsonPropertyName("jacobian_count")] int CurveCount,
        [property: JsonPropertyName("curves")] IReadOnlyList<string> Curves);

    private sealed record CharacterDto(
        [property: JsonPropertyName("group")] string Group,
        [property: JsonPropertyName("group_order")] int GroupOrder,
        [property: JsonPropertyName("label")] string Label,
        [property: JsonPropertyName("counter")] int Counter,
        [property: JsonPropertyName("cyclotomic_n")] int RootOrder,
        [property: JsonPropertyName("values")] IReadOnlyList<IReadOnlyList<IReadOnlyList<int>>> Values);
}
