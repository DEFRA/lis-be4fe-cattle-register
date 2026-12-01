// <copyright file="RegistrationBundleRequestExtensions.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Be4Fe.Models.Submission;

using Defra.Livestock.Sdk.Submissions.Models;

public static class RegistrationBundleRequestExtensions
{
    public static RegistrationBundleRequest FromSubmissionTransferRequest(this SubmissionTransferRequest submission)
    {
        var request = new RegistrationBundleRequest
        {
            ClientReference = submission.SubmissionId,
            Holding = new HoldingRequest
            {
                Cph = submission.Cph,
            },
            SubmittedBy = "system",
            Animals = [.. submission.Animals.Select(animal => animal.FromSubmissionTransferRequest())],
        };

        return request;
    }
}
