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

/// <summary>Payload to create or modify a person. Identifiers and phones cannot be set through it.</summary>
public sealed record PersonRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public required string Name { get; init; }

    [Required, StringLength(100, MinimumLength = 1)]
    public required string Surname { get; init; }

    [Range(0, 150)]
    public int Age { get; init; }

    [StringLength(50)]
    public string? SerialNumber { get; init; }

    public Person ToEntity(int personId = 0) => new()
    {
        PersonId = personId,
        Name = Name,
        Surname = Surname,
        Age = Age,
        SerialNumber = SerialNumber
    };
}
