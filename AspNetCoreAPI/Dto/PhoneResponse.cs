/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Models;

namespace AspNetCoreAPI.Dto;

/// <summary>A phone as returned by the API.</summary>
public sealed record PhoneResponse(int PhoneId, string Prefix, string Number, int PersonId)
{
    public static PhoneResponse From(Phone p) => new(p.PhoneId, p.Prefix, p.Number, p.PersonId);
}
