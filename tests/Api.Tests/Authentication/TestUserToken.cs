// <copyright file="TestUserToken.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Api.Tests.Authentication;

using System.Buffers.Text;
using System.Text;

/// <summary>
/// Builds the unsigned hub token a spoke forwards in <c>x-lis-jwt-assertion</c>; the API only decodes it.
/// </summary>
internal static class TestUserToken
{
    public const string DefaultSubject = "user-1";

    public static string Create(string subject = DefaultSubject) =>
        $"{Encode("""{"alg":"none"}""")}.{Encode($$"""{"iss":"https://hub.test","sub":"{{subject}}"}""")}.x";

    private static string Encode(string json) => Base64Url.EncodeToString(Encoding.UTF8.GetBytes(json));
}
