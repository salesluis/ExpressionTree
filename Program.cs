using System.Linq.Expressions;
using LinqToSql;
using LinqToSql.Expr;
using LinqToSql.Models;

Expression<Func<Person, bool>> lambda = ExprExample.Create();
Func<Person,bool> func = lambda.Compile();

var p1 = new Person { Name = "João" };
var p2 = new Person { Name = "Anastácia" };
        
Console.WriteLine(func(p1));  // False (4 caracteres)
Console.WriteLine(func(p2));  // True (9 caracteres)
Console.WriteLine($"Expression: {lambda}");

Console.WriteLine();
Console.WriteLine("##################  Árvore de Expressão  ##################");
Console.WriteLine();

ExpressionTreeVisualizer.PrintTree(lambda.Body);