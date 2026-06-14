using DissertationMeetings.Infrastructure;
using LinqToDB.Data;
using LinqToDB.Mapping;
using NetArchTest.Rules;
using System.Reflection;

namespace ArchitectureTests.Infrastructure;

public class InfrastructureTests
{
    private static readonly Assembly InfrastructureAssembly = typeof(DependencyInjection).Assembly;

    [Fact]
    public void Repositories_Should_HaveRepositoryPostfix()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .ResideInNamespaceContaining("Repositories")
            .Should()
            .HaveNameEndingWith("Repository")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void DataConnections_Should_HaveDataConnectionPostfix()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .Inherit(typeof(DataConnection))
            .Should()
            .HaveNameEndingWith("DataConnection")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void MappingSchemas_Should_HaveMappingSchemaPostfix()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .That()
            .Inherit(typeof(MappingSchema))
            .Should()
            .HaveNameEndingWith("MappingSchema")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
