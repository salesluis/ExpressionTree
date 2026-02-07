using System.Linq.Expressions;

namespace LinqToSql;

public static class ExpressionTreeVisualizer
{
    public static void PrintTree(Expression expr, int indent = 0)
    {
        string indentation = new string(' ', indent * 2);
        
        Console.WriteLine($"{indentation}{expr.NodeType}: {expr.Type.Name}");
        
        switch (expr)
        {
            case BinaryExpression binary:
                Console.WriteLine($"{indentation}  Operator: {binary.Method?.Name ?? binary.NodeType.ToString()}");
                Console.WriteLine($"{indentation}  Left:");
                PrintTree(binary.Left, indent + 2);
                Console.WriteLine($"{indentation}  Right:");
                PrintTree(binary.Right, indent + 2);
                break;
                
            case MemberExpression member:
                Console.WriteLine($"{indentation}  Member: {member.Member.Name}");
                if (member.Expression != null)
                {
                    Console.WriteLine($"{indentation}  On:");
                    PrintTree(member.Expression, indent + 2);
                }
                break;
                
            case ConstantExpression constant:
                Console.WriteLine($"{indentation}  Value: {constant.Value}");
                break;
                
            case ParameterExpression parameter:
                Console.WriteLine($"{indentation}  Name: {parameter.Name}");
                break;
                
            case MethodCallExpression method:
                Console.WriteLine($"{indentation}  Method: {method.Method.Name}");
                Console.WriteLine($"{indentation}  Object:");
                if (method.Object != null)
                    PrintTree(method.Object, indent + 2);
                Console.WriteLine($"{indentation}  Arguments:");
                foreach (var arg in method.Arguments)
                    PrintTree(arg, indent + 2);
                break;
        }
    }
}