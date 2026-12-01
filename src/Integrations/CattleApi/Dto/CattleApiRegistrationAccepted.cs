// <copyright file="CattleApiRegistrationAccepted.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.CattleApi.Dto;

/// <summary>
/// The cattle API's answer to an accepted registration bundle.
/// </summary>
public sealed class CattleApiRegistrationAccepted
{
    public Guid Id { get; init; }

    public string? ClientReference { get; init; }

    public string? Status { get; init; }
}
