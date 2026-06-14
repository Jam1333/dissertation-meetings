using Ardalis.ApiEndpoints;
using DissertationMeetings.Api;
using NetArchTest.Rules;
using System;
using System.Reflection;
using Xunit;

namespace ArchitectureTests.Presentation;

public class PresentationTests
{
    private static readonly Assembly PresentationAssembly = typeof(AssemblyReference).Assembly;

    [Fact]
    public void Endpoints_Should_HaveEndpointPostfix()
    {
        var result = Types.InAssembly(PresentationAssembly)
            .That()
            .ResideInNamespaceContaining("Endpoints")
            .Should()
            .HaveNameEndingWith("Endpoint")
            .Or()
            .HaveNameEndingWith("Request")
            .Or()
            .HaveNameEndingWith("RequestBody")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
