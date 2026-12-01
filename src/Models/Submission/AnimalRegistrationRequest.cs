// <copyright file="AnimalRegistrationRequest.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

/// <summary>
/// Represents the request payload for registering an individual animal within a cattle registration bundle.
/// </summary>
public class AnimalRegistrationRequest
{
    /// <summary>
    /// Gets or sets the unique ear tag identifier of the animal.
    /// </summary>
    public required string EarTag { get; set; }

    /// <summary>
    /// Gets or sets the date of birth of the animal.
    /// </summary>
    public required DateOnly DateOfBirth { get; set; }

    /// <summary>
    /// Gets or sets the sex of the animal.
    /// </summary>
    public required string Sex { get; set; }

    /// <summary>
    /// Gets or sets the breed code or name of the animal.
    /// </summary>
    public required string Breed { get; set; }

    /// <summary>
    /// Gets or sets the dam details for the animal registration.
    /// </summary>
    public required DamRegistrationRequest Dam { get; set; }

    /// <summary>
    /// Gets or sets the sire details for the animal registration.
    /// </summary>
    public SireRegistrationRequest? Sire { get; set; }
}
