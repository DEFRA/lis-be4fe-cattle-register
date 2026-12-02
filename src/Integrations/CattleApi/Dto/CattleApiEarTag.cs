// <copyright file="CattleApiEarTag.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.CattleApi.Dto;

/// <summary>
/// One ear tag from the cattle API's holding ear tags response (camelCase JSON).
/// </summary>
public sealed record CattleApiEarTag(string? Tag, string? Status);
