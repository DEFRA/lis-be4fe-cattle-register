// <copyright file="CattleHoldingRestClientTest.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Api.Tests.CattleApi;

using System.Diagnostics.CodeAnalysis;
using System.Net;
using Defra.Livestock.Be4Fe.CattleApi;
using Defra.Livestock.Be4Fe.Models.Lookups.Models;
using Defra.Livestock.Be4Fe.Models.Submission;
using Defra.Livestock.Sdk.Api.Strategies.Abstractions.Exceptions;
using Defra.Livestock.Sdk.Api.Strategies.Abstractions.Operations.Http.Rest.Client;
using Defra.Livestock.Sdk.Api.Strategies.Operations;
using Defra.Livestock.Sdk.Api.Strategies.Operations.Http.Rest.Client;
using Microsoft.Extensions.Logging.Abstractions;
using ServiceUnavailableException = Defra.Livestock.Be4Fe.CattleApi.ServiceUnavailableException;

public sealed class CattleHoldingRestClientTest
{
    private const string TwoCattle = """
        [
          {"earTag":"UK200000000001","dateBirth":"2023-02-01","dateOnCph":"2023-02-15","sex":"Male","breed":"Aberdeen Angus","breedCode":"AA","breedName":"Aberdeen Angus","status":"Alive","errors":[]},
          {"earTag":"UK200000000002","dateBirth":null,"dateOnCph":null,"sex":null,"breed":null,"breedCode":null,"breedName":null,"status":"Alive","errors":[]}
        ]
        """;

    private readonly StubHttpMessageHandler handler = new();

    public static TheoryData<Exception> TransportFailures => new()
    {
        new HttpRequestException("Connection refused (cattle-api.test:80)", new System.Net.Sockets.SocketException(111)),
        new HttpRequestException("Name or service not known (cattle-api.test:80)"),
        new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout.", new TimeoutException()),
    };

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public async Task ClientShouldFailClearlyWhenTheApiKeyIsNotConfigured(string? apiKey)
    {
        var client = CreateClient(apiKey: apiKey);

        var exception = await Should.ThrowAsync<InvalidOperationException>(
            () => client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken));

        exception.Message.ShouldContain("CattleApi:ApiKey");
        handler.Requests.ShouldBeEmpty();
    }

    [Fact]
    public async Task SearchCattleShouldThrowArgumentExceptionWhenTheCattleApiRejectsTheCph()
    {
        handler.RespondWith(HttpStatusCode.BadRequest, """{"title":"Bad Request","status":400}""");
        var client = CreateClient();

        await Should.ThrowAsync<ArgumentException>(
            () => client.SearchCattleAsync("2/1/1", new CattleSearchQuery(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SearchCattleShouldPropagateOtherFailures()
    {
        handler.RespondWith(HttpStatusCode.Unauthorized, """{"title":"Unauthorized","status":401}""");
        var client = CreateClient();

        await Should.ThrowAsync<RestResponseException>(
            () => client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("22/001")]
    [InlineData("22/001/0001/extra")]
    [InlineData(" ")]
    public async Task SearchCattleShouldRejectMalformedCphWithoutCallingTheApi(string cph)
    {
        var client = CreateClient();

        await Should.ThrowAsync<ArgumentException>(() => client.SearchCattleAsync(cph, new CattleSearchQuery(), TestContext.Current.CancellationToken));
        handler.Requests.ShouldBeEmpty();
    }

    [Fact]
    public async Task SearchCattleShouldCallTheCattleRouteWithoutFiltersByDefault()
    {
        handler.RespondWith(HttpStatusCode.OK, TwoCattle);
        var client = CreateClient();

        var cattle = await client.SearchCattleAsync("22-001-0001", new CattleSearchQuery(), TestContext.Current.CancellationToken);

        handler.Requests.ShouldHaveSingleItem().RequestUri!.ToString().ShouldBe("http://cattle-api.test/v1/holdings/22/001/0001/cattle");
        cattle.Count.ShouldBe(2);
    }

    [Fact]
    public async Task SearchCattleShouldSendTheApiKey()
    {
        handler.RespondWith(HttpStatusCode.OK, "[]");
        var client = CreateClient(apiKey: "test-key");

        await client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken);

        var request = handler.Requests.ShouldHaveSingleItem();
        request.Method.ShouldBe(HttpMethod.Get);
        request.Headers.GetValues(CattleHoldingRestClient.ApiKeyHeaderName).ShouldBe(["test-key"]);
    }

    [Fact]
    public async Task SearchCattleShouldPassSuppliedFiltersAsQueryParameters()
    {
        handler.RespondWith(HttpStatusCode.OK, "[]");
        var client = CreateClient();

        var cattle = await client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(Eartag: " UK2000 ", Breed: "AA", Sex: "female"), TestContext.Current.CancellationToken);

        handler.Requests.ShouldHaveSingleItem().RequestUri!.Query.ShouldBe("?earTag=UK2000&breed=AA&sex=female");
        cattle.ShouldBeEmpty();
    }

    [Fact]
    public async Task SearchCattleShouldMapEachAnimalIncludingSparseRecords()
    {
        handler.RespondWith(HttpStatusCode.OK, TwoCattle);
        var client = CreateClient();

        var cattle = (await client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken)).ToList();

        cattle[0].CattleId.ShouldBe("UK200000000001");
        cattle[0].Eartag.ShouldBe("UK200000000001");
        cattle[0].Breed.ShouldBe("Aberdeen Angus");
        cattle[0].BreedCode.ShouldBe("AA");
        cattle[0].BreedName.ShouldBe("Aberdeen Angus");
        cattle[0].DateOfBirth.ShouldBe(new DateOnly(2023, 2, 1));
        cattle[0].DateOnCph.ShouldBe(new DateOnly(2023, 2, 15));
        cattle[0].Sex.ShouldBe("Male");
        cattle[0].Status.ShouldBe("Alive");

        cattle[1].Eartag.ShouldBe("UK200000000002");
        cattle[1].Breed.ShouldBe(string.Empty);
        cattle[1].DateOfBirth.ShouldBeNull();
        cattle[1].Sex.ShouldBe(string.Empty);
    }

    [Fact]
    public async Task SearchCattleShouldThrowHoldingNotFoundOn404()
    {
        handler.RespondWith(HttpStatusCode.NotFound, """{"title":"Not Found","status":404}""");
        var client = CreateClient();

        await Should.ThrowAsync<HoldingNotFoundException>(
            () => client.SearchCattleAsync("22/050/0050", new CattleSearchQuery(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ClientShouldFailClearlyWhenTheBaseUrlIsNotConfigured()
    {
        var client = CreateClient(baseUrl: string.Empty);

        var exception = await Should.ThrowAsync<InvalidOperationException>(
            () => client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken));

        exception.Message.ShouldContain("CattleApi:BaseUrl");
        handler.Requests.ShouldBeEmpty();
    }

    [Theory]
    [SuppressMessage(
        "Usage",
        "xUnit1045:Avoid using TheoryData type arguments that are not serializable",
        Justification = "Exception instances cannot be natively serialized by xUnit but are required for this test state.")]
    [MemberData(nameof(TransportFailures))]
    public async Task SearchCattleAsync_ThrowsServiceUnavailable_WhenTheCattleApiCannotBeReached(Exception failure)
    {
        handler.FailWith(failure);
        var client = CreateClient();

        var exception = await Should.ThrowAsync<ServiceUnavailableException>(
            () => client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken));

        exception.InnerException.ShouldBeOfType<RestRequestException>().InnerException.ShouldBeSameAs(failure);
    }

    [Fact]
    public async Task ClientShouldNotTreatCallerCancellationAsTheCattleApiBeingUnavailable()
    {
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();
        handler.FailWith(new TaskCanceledException("The operation was canceled.", null, cancellation.Token));
        var client = CreateClient();

        var exception = await Should.ThrowAsync<Exception>(() => client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), cancellation.Token));

        exception.ShouldNotBeOfType<ServiceUnavailableException>();
    }

    [Theory]
    [InlineData(HttpStatusCode.Unauthorized)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.InternalServerError)]
    public async Task SearchCattleAsync_DoesNotTreatAuthOrServerFailuresAsUnavailable(HttpStatusCode statusCode)
    {
        // A rejected key or an outright cattle API fault is not retryable: it stays a 500 through ApiExceptionHandler.
        handler.RespondWith(statusCode, $$"""{"status":{{(int)statusCode}}}""");
        var client = CreateClient();

        await Should.ThrowAsync<RestResponseException>(
            () => client.SearchCattleAsync("22/001/0001", new CattleSearchQuery(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SubmitRegistrationBundleShouldPostTheBundleAsCamelCaseJsonAndReturnTheAcceptedId()
    {
        var id = Guid.NewGuid();
        handler.RespondWith(HttpStatusCode.OK, $$"""{"id":"{{id}}","clientReference":"ABC-DEF-GHJ","status":"accepted"}""");
        var client = CreateClient(apiKey: "test-key");

        var result = await client.SubmitRegistrationBundleAsync(CreateBundle(), TestContext.Current.CancellationToken);

        result.ShouldBe(id);
        var request = handler.Requests.ShouldHaveSingleItem();
        request.Method.ShouldBe(HttpMethod.Post);
        request.RequestUri!.ToString().ShouldBe("http://cattle-api.test/v1/registrations");
        request.Headers.GetValues(CattleHoldingRestClient.ApiKeyHeaderName).ShouldBe(["test-key"]);
        var body = handler.RequestBodies.ShouldHaveSingleItem();
        body.ShouldNotBeNull();
        body.ShouldContain("\"clientReference\":\"ABC-DEF-GHJ\"");
        body.ShouldContain("\"cph\":\"22/001/0001\"");
        body.ShouldContain("\"earTag\":\"UK200000000001\"");
        body.ShouldContain("\"dateOfBirth\":\"2024-03-01\"");
    }

    [Fact]
    public async Task SubmitRegistrationBundleShouldThrowArgumentExceptionWhenTheCattleApiRejectsTheBundle()
    {
        handler.RespondWith(HttpStatusCode.BadRequest, """{"title":"One or more validation errors occurred.","status":400}""");
        var client = CreateClient();

        await Should.ThrowAsync<ArgumentException>(
            () => client.SubmitRegistrationBundleAsync(CreateBundle(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task SubmitRegistrationBundleShouldThrowServiceUnavailableWhenTheCattleApiAnswers503()
    {
        handler.RespondWith(HttpStatusCode.ServiceUnavailable, """{"title":"Service Unavailable","status":503}""");
        var client = CreateClient();

        await Should.ThrowAsync<ServiceUnavailableException>(
            () => client.SubmitRegistrationBundleAsync(CreateBundle(), TestContext.Current.CancellationToken));
    }

    [Theory]
    [SuppressMessage(
        "Usage",
        "xUnit1045:Avoid using TheoryData type arguments that are not serializable",
        Justification = "Exception instances cannot be natively serialized by xUnit but are required for this test state.")]
    [MemberData(nameof(TransportFailures))]
    public async Task SubmitRegistrationBundleShouldThrowServiceUnavailableWhenTheCattleApiCannotBeReached(Exception failure)
    {
        handler.FailWith(failure);
        var client = CreateClient();

        await Should.ThrowAsync<ServiceUnavailableException>(
            () => client.SubmitRegistrationBundleAsync(CreateBundle(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetUnallocatedEarTagsShouldRequestTheNewTagsOnTheHolding()
    {
        handler.RespondWith(HttpStatusCode.OK, """[{"tag":"UK123456700001","status":"NEW"},{"tag":null,"status":"NEW"},{"tag":"UK123456700002","status":"NEW"}]""");
        var client = CreateClient(apiKey: "test-key");

        var tags = await client.GetUnallocatedEarTagsAsync("22/001/0001", TestContext.Current.CancellationToken);

        tags.ShouldBe(["UK123456700001", "UK123456700002"]);
        var request = handler.Requests.ShouldHaveSingleItem();
        request.Method.ShouldBe(HttpMethod.Get);
        request.RequestUri!.ToString().ShouldBe("http://cattle-api.test/v1/holdings/22/001/0001/ear-tags?status=NEW");
        request.Headers.GetValues(CattleHoldingRestClient.ApiKeyHeaderName).ShouldBe(["test-key"]);
    }

    [Fact]
    public async Task GetUnallocatedEarTagsShouldReturnNoTagsWhenTheHoldingHasNone()
    {
        handler.RespondWith(HttpStatusCode.OK, "[]");
        var client = CreateClient();

        var tags = await client.GetUnallocatedEarTagsAsync("22/001/0001", TestContext.Current.CancellationToken);

        tags.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, typeof(ArgumentException))]
    [InlineData(HttpStatusCode.ServiceUnavailable, typeof(ServiceUnavailableException))]
    [InlineData(HttpStatusCode.NotFound, typeof(RestResponseException))]
    [InlineData(HttpStatusCode.Unauthorized, typeof(RestResponseException))]
    public async Task GetUnallocatedEarTagsShouldTranslateFailures(HttpStatusCode statusCode, Type expected)
    {
        handler.RespondWith(statusCode, $$"""{"status":{{(int)statusCode}}}""");
        var client = CreateClient();

        await Should.ThrowAsync(
            () => client.GetUnallocatedEarTagsAsync("22/001/0001", TestContext.Current.CancellationToken),
            expected);
    }

    [Fact]
    public async Task GetUnallocatedEarTagsShouldThrowServiceUnavailableWhenTheCattleApiCannotBeReached()
    {
        handler.FailWith(new HttpRequestException("Connection refused (cattle-api.test:80)"));
        var client = CreateClient();

        await Should.ThrowAsync<ServiceUnavailableException>(
            () => client.GetUnallocatedEarTagsAsync("22/001/0001", TestContext.Current.CancellationToken));
    }

    private static RegistrationBundleRequest CreateBundle() => new()
    {
        ClientReference = "ABC-DEF-GHJ",
        Holding = new HoldingRequest { Cph = "22/001/0001" },
        SubmittedBy = "system",
        Animals =
        [
            new AnimalRegistrationRequest
            {
                EarTag = "UK200000000001",
                DateOfBirth = new DateOnly(2024, 3, 1),
                Sex = "Female",
                Breed = "AA",
                Dam = new DamRegistrationRequest { Type = "Natural", GeneticDamEarTag = "UK100000000001", SurrogateDamEarTag = string.Empty },
            },
        ],
    };

    private CattleHoldingRestClient CreateClient(string baseUrl = "http://cattle-api.test/", string? apiKey = "key")
    {
        var options = new CattleApiOptions { BaseUrl = baseUrl, ApiKey = apiKey };
        var factory = new RestStrategyFactory<CattleHoldingRestClient>(new StubServiceProvider(handler));

        return new CattleHoldingRestClient(factory, options, NullLogger<CattleHoldingRestClient>.Instance);
    }

    /// <summary>
    /// Supplies a fresh SDK REST client over the stub transport each time the factory builds a strategy.
    /// </summary>
    private sealed class StubServiceProvider(StubHttpMessageHandler handler) : IServiceProvider
    {
        public object? GetService(Type serviceType)
        {
            return serviceType == typeof(IRestHttpClient)
                ? new RestHttpClient(new HttpClient(handler), NullLogger<RestHttpClient>.Instance)
                : null;
        }
    }
}
