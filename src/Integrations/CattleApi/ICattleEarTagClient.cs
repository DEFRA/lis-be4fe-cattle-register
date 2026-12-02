// <copyright file="ICattleEarTagClient.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.CattleApi;

/// <summary>
/// Reads the ear tags issued to a holding from the cattle API. Every member throws
/// <see cref="ServiceUnavailableException"/> when the cattle API cannot be reached (connection refused, DNS failure or
/// timeout) or answers 503, so callers can retry.
/// </summary>
public interface ICattleEarTagClient
{
    /// <summary>
    /// Lists the tags on the holding that can be allocated to an animal: the ones the cattle API reports as <c>NEW</c>.
    /// </summary>
    /// <param name="cph">The county/parish/holding number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <exception cref="ArgumentException">The CPH is not three segments, or the cattle API rejected the request (400).</exception>
    /// <returns>The ear tag numbers; empty when the holding has none or the cattle API does not know it.</returns>
    Task<IReadOnlyCollection<string>> GetUnallocatedEarTagsAsync(string cph, CancellationToken cancellationToken = default);
}
