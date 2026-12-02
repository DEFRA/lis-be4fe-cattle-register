// <copyright file="CattleApiUnallocatedEarTagSource.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Api.Services;

using Defra.Livestock.Be4Fe.CattleApi;
using Defra.Livestock.Be4Fe.Models.Data;

/// <summary>
/// Reads the unallocated eartags for a holding from the cattle API.
/// </summary>
public sealed class CattleApiUnallocatedEarTagSource(ICattleEarTagClient cattleEarTagClient) : IUnallocatedEarTagSource
{
    public async Task<IReadOnlyCollection<UnallocatedEarTag>> GetUnallocatedEarTagAsync(
        string cph,
        CancellationToken cancellationToken = default)
    {
        var earTags = await cattleEarTagClient.GetUnallocatedEarTagsAsync(cph, cancellationToken);

        return [.. earTags.Select(tag => new UnallocatedEarTag { Eartag = tag })];
    }
}
