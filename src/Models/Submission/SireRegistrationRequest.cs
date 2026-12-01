// <copyright file="SireRegistrationRequest.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

/// <summary>
/// Represents sire details for a cattle registration request.
/// </summary>
public class SireRegistrationRequest
{
    /// <summary>
    /// Gets or sets the ear tag of the sire.
    /// </summary>
    public string? EarTag { get; set; }

    /// <summary>
    /// Gets or sets the name of the sire.
    /// </summary>
    public string? Name { get; set; }
}
