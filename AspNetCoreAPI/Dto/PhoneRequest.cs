/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using System.ComponentModel.DataAnnotations;
using AspNetCoreAPI.Models;

namespace AspNetCoreAPI.Dto;

/// <summary>Payload to create or modify a phone.</summary>
public sealed record PhoneRequest
{
    [Range(1, int.MaxValue)]
    public int PersonId { get; init; }

    [Required, RegularExpression(@"^\+\d{1,4}$", ErrorMessage = "Prefix must look like +39.")]
    public required string Prefix { get; init; }

    [Required, RegularExpression(@"^\d{1,15}$", ErrorMessage = "Number must contain 1 to 15 digits.")]
    public required string Number { get; init; }

    public Phone ToEntity(int phoneId = 0) => new()
    {
        PhoneId = phoneId,
        PersonId = PersonId,
        Prefix = Prefix,
        Number = Number
    };
}
