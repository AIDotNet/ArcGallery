using System.Text.Json.Serialization;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>Source-generated JSON serializer context for all contributor datasets, JWKS, and PNG proof envelopes
/// (NativeAOT and WebAssembly trimming safe).</summary>
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    WriteIndented = false)]
[JsonSerializable(typeof(ContributorDataset))]
[JsonSerializable(typeof(ContributorCard))]
[JsonSerializable(typeof(ContributorHighlight))]
[JsonSerializable(typeof(ContributorStats))]
[JsonSerializable(typeof(ContributorJwks))]
[JsonSerializable(typeof(ContributorJwk))]
[JsonSerializable(typeof(CardProofEnvelope))]
[JsonSerializable(typeof(ContributorCurationFile))]
[JsonSerializable(typeof(ContributorCurationEntry))]
public sealed partial class ContributorJsonContext : JsonSerializerContext
{
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    WriteIndented = true)]
[JsonSerializable(typeof(ContributorDataset))]
[JsonSerializable(typeof(ContributorJwks))]
[JsonSerializable(typeof(ContributorJwk))]
[JsonSerializable(typeof(ContributorCurationFile))]
public sealed partial class ContributorPrettyJsonContext : JsonSerializerContext
{
}
