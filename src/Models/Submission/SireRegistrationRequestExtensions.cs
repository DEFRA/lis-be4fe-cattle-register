// <copyright file="SireRegistrationRequestExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

using Defra.Livestock.Sdk.Submissions.Models;

internal static class SireRegistrationRequestExtensions
{
    internal static SireRegistrationRequest? SireFromSubmissionTransferRequest(this AnimalResponse animal)
    {
        var tag = animal.Data.GetDataItemValue(RegisterDataItemKeys.SireEarTagNumber);
        var name = animal.Data.GetDataItemValue(RegisterDataItemKeys.SireName);

        if (tag == null && name == null)
        {
            return null;
        }

        return new SireRegistrationRequest
        {
            EarTag = tag,
            Name = name,
        };
    }
}
