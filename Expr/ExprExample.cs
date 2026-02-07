using System.Linq.Expressions;
using LinqToSql.Models;

namespace LinqToSql.Expr;

public static class ExprExample
{
    public static Expression<Func<Person, bool>> Create()
    {
        
        // Parâmetro: pessoa
        ParameterExpression param = Expression.Parameter(typeof(Person), "pessoa");

        // Acesso a propriedade: pessoa.Nome
        MemberExpression nomeProperty = Expression.Property(param, "Name");

        // Acesso a propriedade Length: pessoa.Nome.Length
        MemberExpression lengthProperty = Expression.Property(nomeProperty, "Length");

         // contant 5 para comparação
        ConstantExpression five = Expression.Constant(5);

        // Comparação: pessoa.Nome.Length > 5
        BinaryExpression comparison = Expression.GreaterThan(lengthProperty, five);

        // Lambda completa
        Expression<Func<Person, bool>> lambda = 
            Expression.Lambda<Func<Person, bool>>(comparison, param);
        
        return lambda;
    }
}