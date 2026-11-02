/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Models;
using AspNetCoreAPI.Services;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit.Abstractions;

namespace AspNetCoreAPI.Test;

[Collection("SharedDb")]
public class PersonServiceTest: IClassFixture<WebApplicationFactory<Program>>
{
    private readonly ITestOutputHelper _output;
    private readonly WebApplicationFactory<Program> _factory;
    
    public PersonServiceTest(ITestOutputHelper output,
        WebApplicationFactory<Program> factory)
    {
        this._output = output;
        this._factory = factory;
        this._output.WriteLine("Running tests in " + Directory.GetCurrentDirectory());
    }

    [Fact]
    public void DatabaseShouldExist()
    {
        File.Exists("aspnetcoreapi.db").Should().BeTrue();
    }

    [Fact]
    public async Task ListPersonsTest()
    {
        using var scope = _factory.Services.CreateScope();
        var scopedServices = scope.ServiceProvider;
        var personService = scopedServices.GetRequiredService<IPersonService>();
        
        this._output.WriteLine("List Persons...");
        personService.Should().NotBeNull();
        var size = await personService.Size();
        
        this._output.WriteLine("There are {0} persons", size);
        var persons = await personService.GetAll();
        persons.Should().NotBeNull();
        persons.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task SeedDataTest()
    {
        using var scope = _factory.Services.CreateScope();
        var personService = scope.ServiceProvider.GetRequiredService<IPersonService>();
        var persons = await personService.GetAll();
        persons.Count.Should().Be(15);
        persons.Sum(p => p.Phones.Count).Should().Be(30);
        persons.Should().OnlyContain(p => p.Phones.Count >= 1 && p.Phones.Count <= 2);
    }

    [Fact]
    public async Task GetPersonByPhoneTest()
    {
        using var scope = _factory.Services.CreateScope();
        var personService = scope.ServiceProvider.GetRequiredService<IPersonService>();
        var first = (await personService.GetAll()).First();
        var phone = first.Phones.First();

        var found = await personService.GetPersonByPhone(phone.Prefix, phone.Number);
        found.Should().NotBeNull();
        found!.PersonId.Should().Be(first.PersonId);

        (await personService.GetPersonByPhone("+00", "000")).Should().BeNull();
    }

    [Fact]
    public async Task PhoneCrudTest()
    {
        using var scope = _factory.Services.CreateScope();
        var phoneService = scope.ServiceProvider.GetRequiredService<IPhoneService>();

        var created = await phoneService.AddPhone(new Phone { PersonId = 1001, Prefix = "+39", Number = "999" });
        created.Should().NotBeNull();
        (await phoneService.GetPhone(created!.PhoneId)).Should().NotBeNull();

        var edited = await phoneService.EditPhone(new Phone
            { PhoneId = created.PhoneId, PersonId = 1001, Prefix = "+39", Number = "888" });
        edited!.Number.Should().Be("888");

        (await phoneService.DeletePhone(created.PhoneId)).Should().BeTrue();
        (await phoneService.GetPhone(created.PhoneId)).Should().BeNull();
        (await phoneService.AddPhone(new Phone { PersonId = 1, Prefix = "+1", Number = "1" })).Should().BeNull();
    }
}
