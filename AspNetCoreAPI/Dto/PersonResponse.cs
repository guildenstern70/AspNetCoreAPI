/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Models;

namespace AspNetCoreAPI.Dto;

/// <summary>A person as returned by the API.</summary>
public sealed record PersonResponse(
    int PersonId,
    string? Name,
    string? Surname,
    int Age,
    string? SerialNumber,
    IReadOnlyList<PhoneResponse> Phones)
{
    public static PersonResponse From(Person p) => new(
        p.PersonId, p.Name, p.Surname, p.Age, p.SerialNumber,
        [.. p.Phones.Select(PhoneResponse.From)]);
}
