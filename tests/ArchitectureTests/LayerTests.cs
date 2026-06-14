using DissertationMeetings.Api;
using DissertationMeetings.Domain.Primitives;
using NetArchTest.Rules;
using System;
using System.Reflection;
using Xunit;

namespace ArchitectureTests;

public class LayerTests
{
    private static readonly Assembly DomainAssembly = typeof(Entity).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(DissertationMeetings.Application.DependencyInjection).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(DissertationMeetings.Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly PresentationAssembly = typeof(AssemblyReference).Assembly;

    [Fact]
    public void Domain_Should_NotHaveDependencyOnUpperLayers()
    {
        var result = Types.InAssembly(DomainAssembly)
            .Should()
            .NotHaveDependencyOnAll(
                ApplicationAssembly.GetName().Name,
                InfrastructureAssembly.GetName().Name,
                PresentationAssembly.GetName().Name)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_Should_NotHaveDependencyOnUpperLayers()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .Should()
            .NotHaveDependencyOnAll(
                InfrastructureAssembly.GetName().Name,
                PresentationAssembly.GetName().Name)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Infrastructure_Should_NotHaveDependencyOnUpperLayers()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .Should()
            .NotHaveDependencyOn(PresentationAssembly.GetName().Name)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
