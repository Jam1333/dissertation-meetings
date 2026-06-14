using DissertationMeetings.Application;
using FluentValidation;
using Mediator;
using NetArchTest.Rules;
using System;
using System.Reflection;
using Xunit;

namespace ArchitectureTests.Application;

public class ApplicationTests
{
    public static readonly Assembly ApplicationAssembly = typeof(DependencyInjection).Assembly;

    [Fact]
    public void Commands_Should_HaveCommandPostfix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(IBaseCommand))
            .Should()
            .HaveNameEndingWith("Command")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Queries_Should_HaveQueryPostfix()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .That()
            .ImplementInterface(typeof(IBaseQuery))
            .Should()
            .HaveNameEndingWith("Query")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
