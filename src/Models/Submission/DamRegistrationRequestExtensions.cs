// <copyright file="DamRegistrationRequestExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

using Defra.Livestock.Sdk.Submissions.Models;

internal static class DamRegistrationRequestExtensions
{
    internal static DamRegistrationRequest DamFromSubmissionTransferRequest(this AnimalResponse animal)
    {
        var type = animal.Data.GetDataItemValue(RegisterDataItemKeys.DamType) ?? string.Empty;

        return new DamRegistrationRequest
        {
            Type = type,
            GeneticDamEarTag = animal.Data.GetDataItemValue(RegisterDataItemKeys.GeneticDamEarTagNumber) ?? string.Empty,
            SurrogateDamEarTag = type == "surrogate" ? animal.Data.GetDataItemValue(RegisterDataItemKeys.SurrogateDamEarTagNumber) : null,
        };
    }
}
