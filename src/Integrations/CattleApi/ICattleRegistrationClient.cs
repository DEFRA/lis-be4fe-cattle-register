// <copyright file="ICattleRegistrationClient.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.CattleApi;

using Defra.Livestock.Be4Fe.Models.Submission;

/// <summary>
/// Sends registration bundles to the cattle API. Every member throws <see cref="ServiceUnavailableException"/> when the
/// cattle API cannot be reached (connection refused, DNS failure or timeout) or answers 503, so callers can retry.
/// </summary>
public interface ICattleRegistrationClient
{
    /// <summary>
    /// Posts <paramref name="bundle"/> to the cattle API's <c>v1/registrations</c> endpoint, which queues it for processing.
    /// </summary>
    /// <exception cref="ArgumentException">The cattle API rejected the bundle (400).</exception>
    /// <returns>The id the cattle API gave the accepted bundle.</returns>
    Task<Guid> SubmitRegistrationBundleAsync(RegistrationBundleRequest bundle, CancellationToken cancellationToken = default);
}
