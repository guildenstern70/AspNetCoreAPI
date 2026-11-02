/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Dto;
using AspNetCoreAPI.Models;
using AspNetCoreAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspNetCoreAPI.Components.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PhoneController(
    IPhoneService phoneService,
    ILogger<PhoneController> logger)
    : ControllerBase
{
    /// <summary>
    /// Get all phones
    /// </summary>
    /// <returns>A JSON list of phones</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PhoneResponse>>> Get()
    {
        logger.LogInformation("GET api/phone");
        return Ok((await phoneService.GetAll()).Select(PhoneResponse.From));
    }

    /// <summary>
    /// Get phone by ID
    /// </summary>
    /// <param name="id">Phone ID</param>
    /// <returns>A JSON representation of the phone</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PhoneResponse>> GetById(int id)
    {
        logger.LogInformation("GET api/phone/{Id}", id);
        var phone = await phoneService.GetPhone(id);
        if (phone == null)
        {
            return NotFound();
        }

        return Ok(PhoneResponse.From(phone));
    }

    /// <summary>
    /// Create a new phone
    /// </summary>
    /// <param name="phone">See PhoneRequest object model. PersonId must reference an existing person</param>
    /// <returns>The newly created phone as a JSON document</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PhoneResponse>> Create([FromBody] PhoneRequest phone)
    {
        logger.LogInformation("POST api/phone");
        var created = await phoneService.AddPhone(phone.ToEntity());
        if (created == null)
        {
            return BadRequest("Person not found");
        }

        return CreatedAtAction(nameof(GetById), new { id = created.PhoneId }, PhoneResponse.From(created));
    }

    /// <summary>
    /// Modify phone
    /// </summary>
    /// <param name="id">Phone ID</param>
    /// <param name="phone">A JSON document containing all of the phone attributes. See PhoneRequest object model</param>
    /// <returns>The modified phone JSON document</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PhoneResponse>> Edit(int id, [FromBody] PhoneRequest phone)
    {
        var modified = await phoneService.EditPhone(phone.ToEntity(id));
        if (modified == null)
        {
            return NotFound();
        }

        return Ok(PhoneResponse.From(modified));
    }

    /// <summary>
    /// Delete a phone by ID
    /// </summary>
    /// <param name="id">Phone ID</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteById(int id)
    {
        logger.LogInformation("DELETE api/phone/{Id}", id);
        await phoneService.DeletePhone(id);
        return NoContent();
    }
}
