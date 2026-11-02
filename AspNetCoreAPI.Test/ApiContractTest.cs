/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using System.Net;
using System.Net.Http.Json;
using AspNetCoreAPI.Dto;
using AspNetCoreAPI.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace AspNetCoreAPI.Test;

[Collection("SharedDb")]
public class ApiContractTest(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task InvalidPersonIsRejectedWithValidationProblem()
    {
        var response = await _client.PostAsJsonAsync("/api/person", new { name = "", surname = "X", age = 999 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var problem = await response.Content.ReadFromJsonAsync<Microsoft.AspNetCore.Mvc.ValidationProblemDetails>();
        problem!.Errors.Keys.Should().Contain(["Name", "Age"]);
    }

    [Fact]
    public async Task InvalidPhoneIsRejected()
    {
        var response = await _client.PostAsJsonAsync("/api/phone",
            new { personId = 1001, prefix = "39", number = "abc" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePersonIgnoresOverPostedIdAndPhones()
    {
        var response = await _client.PostAsJsonAsync("/api/person", new
        {
            personId = 5000,
            name = "Test",
            surname = "Dto",
            age = 30,
            phones = new[] { new { prefix = "+39", number = "1" } }
        });

        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<PersonResponse>();
        created!.PersonId.Should().NotBe(5000);
        created.Phones.Should().BeEmpty();

        (await _client.DeleteAsync($"/api/person/{created.PersonId}")).StatusCode
            .Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task EditUnknownPersonReturnsNotFound()
    {
        var response = await _client.PutAsJsonAsync("/api/person/999999",
            new { name = "A", surname = "B", age = 20 });

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
