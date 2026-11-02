/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Models;

namespace AspNetCoreAPI.Services;

public interface IPhoneService
{
    Task<List<Phone>> GetAll();
    Task<Phone?> GetPhone(int id);
    Task<Phone?> AddPhone(Phone p);
    Task<Phone?> EditPhone(Phone p);
    Task<bool> DeletePhone(int id);
}
