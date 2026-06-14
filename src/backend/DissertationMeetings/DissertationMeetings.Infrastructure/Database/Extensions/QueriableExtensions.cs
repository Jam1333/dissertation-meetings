using System.Linq.Expressions;
using System.Reflection;
using static LinqToDB.Reflection.Methods.LinqToDB.Insert;

namespace DissertationMeetings.Infrastructure.Database.Extensions;

public static class QueryableExtensions
{
    public static IQueryable<TParent> ApplyPagination<TParent>(
        this IQueryable<TParent> query,
        int page,
        int pageSize)
    {
        return query
            .Skip((page - 1) * pageSize)
            .Take(pageSize);
    }

    public static IQueryable<TParent> LoadWithProjection<TParent, TChild>(
        this IQueryable<TParent> query,
        Expression<Func<TParent, IEnumerable<TChild>>> childSelector)
    {
        // This creates a clean projection that can be translated to SQL
        return query.Select(parent => new
        {
            Parent = parent,
            Children = childSelector.Compile()(parent).ToList()
        })
        .AsEnumerable() // Switch to in-memory from this point
        .Select(x =>
        {
            // Use reflection to set the children if no setter is available
            var propertyName = GetPropertyName(childSelector);
            var property = typeof(TParent).GetProperty(propertyName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

            if (property != null && property.CanWrite)
            {
                property.SetValue(x.Parent, x.Children);
            }

            return x.Parent;
        })
        .AsQueryable(); // Convert back to IQueryable
    }

    public static IQueryable<TParent> IgnoreProperty<TParent>(
        this IQueryable<TParent> query,
        params IEnumerable<string> ignoredProperties)
    {
        var entityType = typeof(TParent);
        var parameter = Expression.Parameter(entityType, "x");

        var properties = entityType
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic)
            .Where(p => !ignoredProperties.Contains(p.Name));

        var bindings = properties.Select(prop =>
            Expression.Bind(prop, Expression.Property(parameter, prop)));

        // Create new expression: x => new T { Prop1 = x.Prop1, Prop2 = x.Prop2, ... }
        var memberInit = Expression.MemberInit(Expression.New(entityType), bindings);
        var lambda = Expression.Lambda<Func<TParent, TParent>>(memberInit, parameter);

        return query.Select(lambda);
    }

    private static string GetPropertyName<TParent, TChild>(
        Expression<Func<TParent, TChild>> expression)
    {
        if (expression.Body is MemberExpression memberExpression)
        {
            return memberExpression.Member.Name;
        }

        if (expression.Body is UnaryExpression unaryExpression &&
            unaryExpression.Operand is MemberExpression unaryMemberExpression)
        {
            return unaryMemberExpression.Member.Name;
        }

        throw new ArgumentException("Expression must be a simple property access", nameof(expression));
    }
}
