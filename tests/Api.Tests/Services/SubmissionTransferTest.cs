// <copyright file="SubmissionTransferTest.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Api.Tests.Services;

using Defra.Livestock.Be4Fe.Api.Services;
using Defra.Livestock.Be4Fe.CattleApi;
using Defra.Livestock.Be4Fe.Models.Submission;
using Defra.Livestock.Sdk.Submissions.Models;
using CattleApiUnavailableException = Defra.Livestock.Be4Fe.CattleApi.ServiceUnavailableException;
using CoreServiceUnavailableException = Defra.Livestock.Sdk.Core.Exceptions.ServiceUnavailableException;

public sealed class SubmissionTransferTest
{
    private readonly FakeCattleRegistrationClient client = new();

    [Fact]
    public async Task TransferShouldSubmitTheMappedBundleToTheCattleApi()
    {
        var transfer = new SubmissionTransfer(client);

        await transfer.TransferAsync(CreateSubmission(), TestContext.Current.CancellationToken);

        var bundle = client.Bundles.ShouldHaveSingleItem();
        bundle.ClientReference.ShouldBe("ABC-DEF-GHJ");
        bundle.Holding.Cph.ShouldBe("22/001/0001");
        bundle.SubmittedBy.ShouldBe("system");

        var animal = bundle.Animals.ShouldHaveSingleItem();
        animal.EarTag.ShouldBe("UK200000000001");
        animal.DateOfBirth.ShouldBe(new DateOnly(2024, 3, 1));
        animal.Sex.ShouldBe("Female");
        animal.Breed.ShouldBe("AA");
        animal.Dam.Type.ShouldBe("Natural");
        animal.Dam.GeneticDamEarTag.ShouldBe("UK100000000001");
        animal.Dam.SurrogateDamEarTag.ShouldBe(string.Empty);
        animal.Sire.ShouldNotBeNull();
        animal.Sire.EarTag.ShouldBe("UK100000000002");
        animal.Sire.Name.ShouldBe("Big Bull");
    }

    [Fact]
    public async Task TransferShouldPassTheCancellationTokenToTheCattleApi()
    {
        using var cancellation = new CancellationTokenSource();
        var transfer = new SubmissionTransfer(client);

        await transfer.TransferAsync(CreateSubmission(), cancellation.Token);

        client.CancellationTokens.ShouldHaveSingleItem().ShouldBe(cancellation.Token);
    }

    [Fact]
    public async Task TransferShouldThrowTheSdkServiceUnavailableExceptionWhenTheCattleApiIsUnavailable()
    {
        // The submissions SDK only keeps the submission a draft for retry on its own ServiceUnavailableException.
        var failure = new CattleApiUnavailableException("The cattle API is temporarily unavailable, try again later.", new HttpRequestException());
        client.FailWith(failure);
        var transfer = new SubmissionTransfer(client);

        var exception = await Should.ThrowAsync<CoreServiceUnavailableException>(
            () => transfer.TransferAsync(CreateSubmission(), TestContext.Current.CancellationToken));

        exception.Message.ShouldBe(failure.Message);
        exception.InnerException.ShouldBeSameAs(failure);
    }

    [Fact]
    public async Task TransferShouldLetARejectedBundlePropagate()
    {
        var failure = new ArgumentException("The cattle API rejected registration bundle 'ABC-DEF-GHJ'.");
        client.FailWith(failure);
        var transfer = new SubmissionTransfer(client);

        var exception = await Should.ThrowAsync<ArgumentException>(
            () => transfer.TransferAsync(CreateSubmission(), TestContext.Current.CancellationToken));

        exception.ShouldBeSameAs(failure);
    }

    [Fact]
    public async Task TransferShouldRejectAMissingSubmission()
    {
        var transfer = new SubmissionTransfer(client);

        await Should.ThrowAsync<ArgumentNullException>(() => transfer.TransferAsync(null!, TestContext.Current.CancellationToken));
        client.Bundles.ShouldBeEmpty();
    }

    private static SubmissionTransferRequest CreateSubmission() => new()
    {
        SubmissionId = "ABC-DEF-GHJ",
        Cph = "22/001/0001",
        CreatedDate = new DateTimeOffset(2026, 11, 30, 9, 0, 0, TimeSpan.Zero),
        Animals =
        [
            new AnimalResponse
            {
                AnimalId = "UK200000000001",
                Status = ItemStatus.Complete,
                Data =
                [
                    Item("earTagNumber", "UK200000000001"),
                    Item("dateOfBirth", "2024-03-01", PropertyTypes.DateOnly),
                    Item("sex", "Female"),
                    Item("breed", "AA"),
                    Item("damType", "Natural"),
                    Item("geneticDamEarTagNumber", "UK100000000001"),
                    Item("surrogateDamEarTagNumber", null),
                    Item("sireEarTagNumber", "UK100000000002"),
                    Item("sireName", "Big Bull"),
                ],
            },
        ],
    };

    private static DataItem Item(string key, string? value, string type = PropertyTypes.String) =>
        new() { Key = key, Value = value, Type = type };

    private sealed class FakeCattleRegistrationClient : ICattleRegistrationClient
    {
        private Exception? failure;

        public List<RegistrationBundleRequest> Bundles { get; } = [];

        public List<CancellationToken> CancellationTokens { get; } = [];

        public void FailWith(Exception exception) => failure = exception;

        public Task<Guid> SubmitRegistrationBundleAsync(RegistrationBundleRequest bundle, CancellationToken cancellationToken = default)
        {
            Bundles.Add(bundle);
            CancellationTokens.Add(cancellationToken);

            return failure is null ? Task.FromResult(Guid.NewGuid()) : Task.FromException<Guid>(failure);
        }
    }
}
