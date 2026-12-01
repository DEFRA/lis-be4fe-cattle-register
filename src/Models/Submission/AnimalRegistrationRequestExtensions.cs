// <copyright file="AnimalRegistrationRequestExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

using Defra.Livestock.Sdk.Submissions.Models;

internal static class AnimalRegistrationRequestExtensions
{
    internal static AnimalRegistrationRequest FromSubmissionTransferRequest(this AnimalResponse animal)
    {
        ArgumentNullException.ThrowIfNull(animal);

        return new AnimalRegistrationRequest
        {
            EarTag = animal.Data.GetDataItemValue(RegisterDataItemKeys.EarTagNumber) ?? string.Empty,
            DateOfBirth = animal.Data.GetDataItemValue<DateOnly>(RegisterDataItemKeys.DateOfBirth),
            Sex = animal.Data.GetDataItemValue(RegisterDataItemKeys.Sex) ?? string.Empty,
            Breed = animal.Data.GetDataItemValue(RegisterDataItemKeys.Breed) ?? string.Empty,
            Dam = animal.DamFromSubmissionTransferRequest(),
            Sire = animal.SireFromSubmissionTransferRequest(),
        };
    }
}
