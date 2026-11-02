/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

namespace AspNetCoreAPI.Models;

public class Phone
{
    public int PhoneId { get; set; }
    public string Prefix { get; init; } = string.Empty;
    public string Number { get; init; } = string.Empty;
    public int PersonId { get; set; }
}
