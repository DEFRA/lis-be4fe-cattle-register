// <copyright file="DamRegistrationRequest.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

/// <summary>
/// Represents dam details for a cattle registration request.
/// </summary>
public class DamRegistrationRequest
{
    /// <summary>
    /// Gets or sets the dam type (e.g., genetic or surrogate).
    /// </summary>
    public required string Type { get; set; }

    /// <summary>
    /// Gets or sets the ear tag of the genetic dam.
    /// </summary>
    public required string GeneticDamEarTag { get; set; }

    /// <summary>
    /// Gets or sets the ear tag of the surrogate dam.
    /// </summary>
    public required string? SurrogateDamEarTag { get; set; }
}
