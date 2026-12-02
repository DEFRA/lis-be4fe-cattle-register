// <copyright file="CattleApiUnallocatedEarTagSourceTest.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Api.Tests.Services;

using Defra.Livestock.Be4Fe.Api.Services;
using Defra.Livestock.Be4Fe.CattleApi;

public sealed class CattleApiUnallocatedEarTagSourceTest
{
    private const string Cph = "12/345/6789";

    [Fact]
    public async Task ShouldReturnTheTagsTheCattleApiHasForTheCph()
    {
        var client = new StubEarTagClient("UK123456700001", "UK123456700002");
        var source = new CattleApiUnallocatedEarTagSource(client);

        var tags = await source.GetUnallocatedEarTagAsync(Cph, TestContext.Current.CancellationToken);

        tags.Select(tag => tag.Eartag).ShouldBe(["UK123456700001", "UK123456700002"]);
        client.RequestedCphs.ShouldHaveSingleItem().ShouldBe(Cph);
    }

    private sealed class StubEarTagClient(params string[] earTags) : ICattleEarTagClient
    {
        public List<string> RequestedCphs { get; } = [];

        public Task<IReadOnlyCollection<string>> GetUnallocatedEarTagsAsync(string cph, CancellationToken cancellationToken = default)
        {
            RequestedCphs.Add(cph);

            return Task.FromResult<IReadOnlyCollection<string>>(earTags);
        }
    }
}
