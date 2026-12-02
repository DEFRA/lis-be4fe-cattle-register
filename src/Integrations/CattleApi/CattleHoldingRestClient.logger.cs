// <copyright file="CattleHoldingRestClient.logger.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.CattleApi;

using Microsoft.Extensions.Logging;

public partial class CattleHoldingRestClient
{
    [LoggerMessage(LogLevel.Information, "Retrieved {Count} cattle from the cattle API. Cph: {Cph}, Filtered: {Filtered}")]
    partial void LogRetrievedCattleForHolding(int count, string cph, bool filtered);

    [LoggerMessage(LogLevel.Information, "Retrieved {Count} unallocated ear tags from the cattle API. Cph: {Cph}")]
    partial void LogRetrievedUnallocatedEarTags(int count, string cph);

    [LoggerMessage(LogLevel.Warning, "The cattle API does not know the holding. Cph: {Cph}")]
    partial void LogHoldingNotFound(string cph);

    [LoggerMessage(LogLevel.Warning, "The cattle API could not be reached. Action: {Action}")]
    partial void LogCattleApiUnreachable(string action, Exception exception);

    [LoggerMessage(LogLevel.Information, "The cattle API accepted the registration bundle. BundleId: {BundleId}, ClientReference: {ClientReference}, Animals: {AnimalCount}")]
    partial void LogRegistrationBundleAccepted(Guid bundleId, string clientReference, int animalCount);

    [LoggerMessage(LogLevel.Warning, "The cattle API rejected the registration bundle. ClientReference: {ClientReference}")]
    partial void LogRegistrationBundleRejected(string clientReference, Exception exception);
}
