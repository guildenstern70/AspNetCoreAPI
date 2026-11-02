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
public class PersonController(
    IPersonService personService,
    ILogger<PersonController> logger)
    : ControllerBase
{
    /// <summary>
    /// Get all persons
    /// </summary>
    /// <returns>A JSON list of persons</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonResponse>>> Get()
    {
        logger.LogInformation("GET api/person");
        var result = await personService.GetAll();
        return Ok(result.Select(PersonResponse.From));
    }

    /// <summary>
    /// Get number of persons
    /// </summary>
    /// <returns>The number of persons in the database</returns>
    [HttpGet("count")]
    public async Task<ActionResult<int>> Size()
    {
        logger.LogInformation("api/count");
        var persons = await personService.Size();
        return Ok(persons);
    }

    /// <summary>
    /// Get person by phone number
    /// </summary>
    /// <param name="prefix">International prefix, e.g. +39 (URL-encode the plus sign as %2B)</param>
    /// <param name="number">Phone number</param>
    /// <returns>A JSON representation of the person owning the phone</returns>
    [HttpGet("byphone")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonResponse>> GetByPhone([FromQuery] string prefix, [FromQuery] string number)
    {
        logger.LogInformation("GET api/person/byphone?prefix={Prefix}&number={Number}", prefix, number);
        var person = await personService.GetPersonByPhone(prefix, number);
        if (person == null)
        {
            return NotFound();
        }

        return Ok(PersonResponse.From(person));
    }

    /// <summary>
    /// Get person by ID
    /// </summary>
    /// <param name="id">Person ID</param>
    /// <returns>A JSON representation of the person</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonResponse>> GetBySerial(int id)
    {
        logger.LogInformation("GET api/person/{Id}", id);
        var person = await personService.GetPerson(id);
        if (person == null)
        {
            return NotFound();
        }

        return Ok(PersonResponse.From(person));
    }

    /// <summary>
    /// Delete a person by ID
    /// </summary>
    /// <param name="id">Person ID</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteById(int id)
    {
        logger.LogInformation("DELETE api/person/{Id}", id);
        await personService.DeletePerson(id);
        return NoContent();
    }

    /// <summary>
    /// Create a new person
    /// </summary>
    /// <param name="person">See PersonRequest object model</param>
    /// <returns>The newly created person as a JSON document</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PersonResponse>> Create([FromBody] PersonRequest person)
    {
        logger.LogInformation("POST api/person");
        var createdPerson = PersonResponse.From(await personService.AddPerson(person.ToEntity()));
        return this.CreatedAtAction(
            nameof(this.GetBySerial), new
            {
                id = createdPerson.PersonId
            }, createdPerson);
    }

    /// <summary>
    /// Modify person
    /// </summary>
    /// <param name="id">Person ID</param>
    /// <param name="person">A JSON document containing all of the person attributes. See PersonRequest object model</param>
    /// <returns>The modified person JSON document</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonResponse>> Edit(int id, [FromBody] PersonRequest person)
    {
        var modifiedPerson = await personService.EditPerson(person.ToEntity(id));
        if (modifiedPerson == null)
        {
            return NotFound();
        }

        return Ok(PersonResponse.From(modifiedPerson));
    }
}