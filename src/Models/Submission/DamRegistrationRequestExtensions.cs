// <copyright file="DamRegistrationRequestExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

using Defra.Livestock.Sdk.Submissions.Models;

internal static class DamRegistrationRequestExtensions
{
    internal static DamRegistrationRequest DamFromSubmissionTransferRequest(this AnimalResponse animal)
    {
        return new DamRegistrationRequest
        {
            Type = animal.Data.GetDataItemValue(RegisterDataItemKeys.DamType) ?? string.Empty,
            GeneticDamEarTag = animal.Data.GetDataItemValue(RegisterDataItemKeys.GeneticDamEarTagNumber) ?? string.Empty,
            SurrogateDamEarTag = animal.Data.GetDataItemValue(RegisterDataItemKeys.SurrogateDamEarTagNumber) ?? string.Empty,
        };
    }
}
