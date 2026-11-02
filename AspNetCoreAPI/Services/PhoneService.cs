/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetCoreAPI.Services;

public class PhoneService(
    ILogger<PhoneService> logger,
    DataContext dbContext) : IPhoneService
{
    public Task<List<Phone>> GetAll()
    {
        logger.LogInformation("Getting all phones from DB");
        return dbContext.Phones.ToListAsync();
    }

    public async Task<Phone?> GetPhone(int id)
    {
        return await dbContext.Phones.FindAsync(id);
    }

    public async Task<Phone?> AddPhone(Phone p)
    {
        logger.LogInformation("Adding one phone to DB");
        if (!await dbContext.Persons.AnyAsync(x => x.PersonId == p.PersonId))
        {
            logger.LogError("Cannot find person with ID = {PersonId}", p.PersonId);
            return null;
        }

        dbContext.Add(p);
        await dbContext.SaveChangesAsync();
        return p;
    }

    public async Task<Phone?> EditPhone(Phone p)
    {
        logger.LogInformation("Modifying existing phone in DB");
        var phone = await dbContext.Phones.FindAsync(p.PhoneId);
        if (phone == null)
        {
            logger.LogError("Cannot find phone with ID = {PhoneId}", p.PhoneId);
            return null;
        }

        if (!await dbContext.Persons.AnyAsync(x => x.PersonId == p.PersonId))
        {
            logger.LogError("Cannot find person with ID = {PersonId}", p.PersonId);
            return null;
        }

        dbContext.Entry(phone).CurrentValues.SetValues(p);

        try
        {
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exception)
        {
            logger.LogError(exception.Message);
            return null;
        }

        return phone;
    }

    public async Task<bool> DeletePhone(int id)
    {
        logger.LogInformation("Deleting phone from DB");
        var phone = await dbContext.Phones.FindAsync(id);
        if (phone == null)
        {
            return false;
        }

        dbContext.Remove(phone);
        await dbContext.SaveChangesAsync();
        return true;
    }
}
