using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using Credfeto.Database.Source.Generation.Exceptions;
using Credfeto.Database.Source.Generation.Extensions;
using Credfeto.Database.Source.Generation.Helpers;
using Credfeto.Database.Source.Generation.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Credfeto.Database.Source.Generation.Receivers;

internal static class DatabaseSyntaxReceiver
{
    private static readonly MethodContext IgnoredMethod = new();

    private static ClassDeclarationSyntax? GetClassDeclarationSyntax(MethodDeclarationSyntax methodDeclarationSyntax)
    {
        return methodDeclarationSyntax.Ancestors().OfType<ClassDeclarationSyntax>().FirstOrDefault();
    }

    private static MethodGeneration? BuildMethod(
        in GeneratorSyntaxContext generatorSyntaxContext,
        MethodDeclarationSyntax methodDeclarationSyntax,
        ClassDeclarationSyntax classDeclarationSyntax,
        List<WarningModelInfo> warnings,
        CancellationToken cancellationToken
    )
    {
        SqlObject? sqlObject = AttributeMappings.GetSqlObject(
            semanticModel: generatorSyntaxContext.SemanticModel,
            methodDeclarationSyntax: methodDeclarationSyntax,
            warnings: warnings,
            cancellationToken: cancellationToken
        );

        if (sqlObject is null)
        {
            return null;
        }

        ClassInfo containingContext = GetClass(
            semanticModel: generatorSyntaxContext.SemanticModel,
            classDeclarationSyntax: classDeclarationSyntax,
            cancellationToken: cancellationToken
        );
        MethodToGenerate methodToGenerate = GetMethod(
            semanticModel: generatorSyntaxContext.SemanticModel,
            methodDeclarationSyntax: methodDeclarationSyntax,
            cancellationToken: cancellationToken
        );

        return new(
            containingContext: containingContext,
            methodToGenerate: methodToGenerate,
            semanticModel: generatorSyntaxContext.SemanticModel,
            sqlObject: sqlObject,
            methodDeclarationSyntax.GetLocation()
        );
    }

    private static MethodToGenerate GetMethod(
        SemanticModel semanticModel,
        MethodDeclarationSyntax methodDeclarationSyntax,
        CancellationToken cancellationToken
    )
    {
        string name = methodDeclarationSyntax.Identifier.Text;

        TypeSyntax returnType = methodDeclarationSyntax.ReturnType;

        MapperInfo? mapperInfo = AttributeMappings.GetMapperInfo(
            semanticModel: semanticModel,
            methodDeclarationSyntax: methodDeclarationSyntax,
            cancellationToken: cancellationToken
        );

        MethodReturnType methodReturnType = GetReturnType(
            semanticModel: semanticModel,
            returnType: returnType,
            mapperInfo: mapperInfo,
            name: name,
            cancellationToken: cancellationToken
        );

        IReadOnlyList<MethodParameter> parameters = GetParameters(
            semanticModel: semanticModel,
            method: methodDeclarationSyntax,
            cancellationToken: cancellationToken
        );

        return new(
            methodDeclarationSyntax.GetAccessType(),
            methodDeclarationSyntax.Modifiers.Any(SyntaxKind.StaticKeyword),
            name: name,
            returnType: methodReturnType,
            parameters: parameters
        );
    }

    private static MethodReturnType GetReturnType(
        SemanticModel semanticModel,
        TypeSyntax returnType,
        MapperInfo? mapperInfo,
        string name,
        CancellationToken cancellationToken
    )
    {
        if (returnType is GenericNameSyntax genericNameSyntax)
        {
            return GetGenericTaskReturnType(
                semanticModel: semanticModel,
                mapperInfo: mapperInfo,
                name: name,
                genericNameSyntax: genericNameSyntax,
                cancellationToken: cancellationToken
            );
        }

        if (returnType is IdentifierNameSyntax identifierNameSyntax)
        {
            return GetNonGenericMethodReturnType(
                semanticModel: semanticModel,
                mapperInfo: mapperInfo,
                name: name,
                identifierNameSyntax: identifierNameSyntax,
                cancellationToken: cancellationToken
            );
        }

        throw new InvalidModelException(message: $"Method {name} does not return a Task");
    }

    private static MethodReturnType GetNonGenericMethodReturnType(
        SemanticModel semanticModel,
        MapperInfo? mapperInfo,
        string name,
        IdentifierNameSyntax identifierNameSyntax,
        CancellationToken cancellationToken
    )
    {
        if (
            !StringComparer.Ordinal.Equals(x: identifierNameSyntax.Identifier.Text, y: "Task")
            && !StringComparer.Ordinal.Equals(x: identifierNameSyntax.Identifier.Text, y: "ValueTask")
        )
        {
            throw new InvalidModelException(message: $"Method {name} does not return a Task or ValueTask");
        }

        ISymbol returnSymbol = ValidateSymbol(
            semanticModel.GetSymbol(node: identifierNameSyntax, cancellationToken: cancellationToken),
            $"Method {name} could not determine task type"
        );

        return new(
            returnType: returnSymbol,
            collectionReturnType: null,
            elementReturnType: null,
            mapperInfo: mapperInfo,
            isNullable: false
        );
    }

    private static ISymbol ValidateSymbol(ISymbol? symbol, string error)
    {
        if (symbol is null)
        {
            throw new InvalidModelException(message: error);
        }

        return symbol;
    }

    private static MethodReturnType GetGenericTaskReturnType(
        SemanticModel semanticModel,
        MapperInfo? mapperInfo,
        string name,
        GenericNameSyntax genericNameSyntax,
        CancellationToken cancellationToken
    )
    {
        if (
            !StringComparer.Ordinal.Equals(x: genericNameSyntax.Identifier.Text, y: "Task")
            && !StringComparer.Ordinal.Equals(x: genericNameSyntax.Identifier.Text, y: "ValueTask")
        )
        {
            throw new InvalidModelException(message: $"Method {name} does not return a Task or ValueTask");
        }

        ISymbol returnSymbol = ValidateSymbol(
            semanticModel.GetSymbol(node: genericNameSyntax, cancellationToken: cancellationToken),
            $"Method {name} could not determine task type"
        );

        TypeSyntax taskReturnType = genericNameSyntax.TypeArgumentList.Arguments[0];

        return taskReturnType switch
        {
            GenericNameSyntax taskGenericNameSyntax => GetCollectionTaskReturnType(
                semanticModel: semanticModel,
                returnSymbol: returnSymbol,
                mapperInfo: mapperInfo,
                name: name,
                taskGenericNameSyntax: taskGenericNameSyntax,
                cancellationToken: cancellationToken
            ),
            PredefinedTypeSyntax predefinedTypeSyntax => GetElementTaskReturnType(
                semanticModel: semanticModel,
                returnSymbol: returnSymbol,
                mapperInfo: mapperInfo,
                name: name,
                elementType: predefinedTypeSyntax,
                isNullable: false,
                cancellationToken: cancellationToken
            ),
            NullableTypeSyntax nullableTypeSyntax => GetElementTaskReturnType(
                semanticModel: semanticModel,
                returnSymbol: returnSymbol,
                mapperInfo: mapperInfo,
                name: name,
                elementType: nullableTypeSyntax.ElementType,
                isNullable: true,
                cancellationToken: cancellationToken
            ),
            IdentifierNameSyntax taskIdentifierNameSyntax => GetElementTaskReturnType(
                semanticModel: semanticModel,
                returnSymbol: returnSymbol,
                mapperInfo: mapperInfo,
                name: name,
                elementType: taskIdentifierNameSyntax,
                isNullable: false,
                cancellationToken: cancellationToken
            ),
            _ => throw new InvalidModelException(message: $"Method {name} does not return a Task"),
        };
    }

    private static MethodReturnType GetCollectionTaskReturnType(
        SemanticModel semanticModel,
        ISymbol returnSymbol,
        MapperInfo? mapperInfo,
        string name,
        GenericNameSyntax taskGenericNameSyntax,
        CancellationToken cancellationToken
    )
    {
        ISymbol? taskSymbol = semanticModel.GetSymbol(
            node: taskGenericNameSyntax,
            cancellationToken: cancellationToken
        );
        ISymbol taskReturnSymbol = ValidateSymbol(taskSymbol, $"Method {name} could not determine task return type");

        TypeSyntax taskReturnElementType = taskGenericNameSyntax.TypeArgumentList.Arguments[0];
        ISymbol? elementSymbol = semanticModel.GetSymbol(
            node: taskReturnElementType,
            cancellationToken: cancellationToken
        );
        ISymbol taskReturnElementSymbol = ValidateSymbol(
            elementSymbol,
            $"Method {name} could not determine task return element type"
        );

        return new(
            returnType: returnSymbol,
            collectionReturnType: taskReturnSymbol,
            elementReturnType: taskReturnElementSymbol,
            mapperInfo: mapperInfo,
            isNullable: false
        );
    }

    private static MethodReturnType GetElementTaskReturnType(
        SemanticModel semanticModel,
        ISymbol returnSymbol,
        MapperInfo? mapperInfo,
        string name,
        TypeSyntax elementType,
        bool isNullable,
        CancellationToken cancellationToken
    )
    {
        ISymbol elementReturnSymbol = ValidateSymbol(
            semanticModel.GetSymbol(node: elementType, cancellationToken: cancellationToken),
            $"Method {name} could not determine task return element type"
        );

        return new(
            returnType: returnSymbol,
            collectionReturnType: null,
            elementReturnType: elementReturnSymbol,
            mapperInfo: mapperInfo,
            isNullable: isNullable
        );
    }

    private static ClassInfo GetClass(
        SemanticModel semanticModel,
        ClassDeclarationSyntax classDeclarationSyntax,
        CancellationToken cancellationToken
    )
    {
        INamedTypeSymbol symbol = (INamedTypeSymbol)ValidateSymbol(
            semanticModel.GetSymbol(node: classDeclarationSyntax, cancellationToken: cancellationToken),
            $"Could not determine class type for {classDeclarationSyntax.Identifier.Text}"
        );

        return new(
            symbol.ContainingNamespace.ToDisplayString(),
            name: symbol.Name,
            classDeclarationSyntax.GetAccessType(),
            classDeclarationSyntax.Modifiers.Any(SyntaxKind.StaticKeyword)
        );
    }

    private static IReadOnlyList<MethodParameter> GetParameters(
        SemanticModel semanticModel,
        MethodDeclarationSyntax method,
        CancellationToken cancellationToken
    )
    {
        return [.. Build(model: semanticModel, parameters: method.ParameterList.Parameters, ct: cancellationToken)];

        static IEnumerable<MethodParameter> Build(
            SemanticModel model,
            SeparatedSyntaxList<ParameterSyntax> parameters,
            CancellationToken ct
        )
        {
            foreach (ParameterSyntax parameter in parameters)
            {
                yield return GetParameter(semanticModel: model, parameter: parameter, cancellationToken: ct);
            }
        }
    }

    private static MethodParameter GetParameter(
        SemanticModel semanticModel,
        ParameterSyntax parameter,
        CancellationToken cancellationToken
    )
    {
        string parameterName = parameter.Identifier.Text;
        ISymbol pType = ValidateSymbol(
            semanticModel.GetSymbol(node: parameter, cancellationToken: cancellationToken),
            $"Could not determine type of parameter {parameterName}"
        );

        MapperInfo? mapperInfo = AttributeMappings.GetMapperInfo(
            semanticModel: semanticModel,
            parameterSyntax: parameter,
            cancellationToken: cancellationToken
        );

        string displayType = GetParameterType(pType: pType);

        bool nullable = displayType.EndsWith(value: "?", comparisonType: StringComparison.Ordinal);

        return IsContextParameter(displayType)
            ? new(
                name: parameterName,
                type: pType,
                usage: MethodParameterUsage.CONTEXT,
                nullable: nullable,
                mapperInfo: null
            )
            : new(
                name: parameterName,
                type: pType,
                usage: MethodParameterUsage.DB,
                nullable: nullable,
                mapperInfo: mapperInfo
            );
    }

    private static string GetParameterType(ISymbol pType)
    {
        return ((IParameterSymbol)pType).Type.ToDisplayString();
    }

    private static bool IsContextParameter(string displayType)
    {
        return StringComparer.Ordinal.Equals(x: displayType, y: typeof(DbConnection).FullName)
            || StringComparer.Ordinal.Equals(x: displayType, y: typeof(CancellationToken).FullName);
    }

    [SuppressMessage("Roslynator.Analyzers", "RCS1231: Make parameter ref-read-only", Justification = "False positive")]
    public static MethodContext GetMethodDetails(
        GeneratorSyntaxContext generatorSyntaxContext,
        CancellationToken cancellationToken
    )
    {
        MethodDeclarationSyntax methodDeclarationSyntax = (MethodDeclarationSyntax)generatorSyntaxContext.Node;

        if (methodDeclarationSyntax.AttributeLists.Count == 0)
        {
            return IgnoredMethod;
        }

        if (!methodDeclarationSyntax.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return IgnoredMethod;
        }

        ClassDeclarationSyntax? classDeclarationSyntax = GetClassDeclarationSyntax(methodDeclarationSyntax);

        if (classDeclarationSyntax is null)
        {
            return IgnoredMethod;
        }

        if (!classDeclarationSyntax.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return IgnoredMethod;
        }

        Location location = generatorSyntaxContext.Node.GetLocation();

        try
        {
            return Build(
                generatorSyntaxContext: generatorSyntaxContext,
                methodDeclarationSyntax: methodDeclarationSyntax,
                classDeclarationSyntax: classDeclarationSyntax,
                cancellationToken: cancellationToken
            );
        }
        catch (InvalidModelException exception)
        {
            return new(invalidModel: new InvalidModelInfo(location: location, message: exception.Message));
        }
        catch (Exception exception)
        {
            return new(errorInfo: new ErrorInfo(location: location, exception: exception));
        }
    }

    private static MethodContext Build(
        in GeneratorSyntaxContext generatorSyntaxContext,
        MethodDeclarationSyntax methodDeclarationSyntax,
        ClassDeclarationSyntax classDeclarationSyntax,
        CancellationToken cancellationToken
    )
    {
        List<WarningModelInfo> warnings = [];
        MethodGeneration? method = BuildMethod(
            generatorSyntaxContext: generatorSyntaxContext,
            methodDeclarationSyntax: methodDeclarationSyntax,
            classDeclarationSyntax: classDeclarationSyntax,
            warnings: warnings,
            cancellationToken: cancellationToken
        );

        return method is null ? IgnoredMethod : new(methodGeneration: method, warnings: NullIfEmpty(warnings));
    }

    private static List<WarningModelInfo>? NullIfEmpty(List<WarningModelInfo> warnings)
    {
        return warnings.Count != 0 ? warnings : null;
    }
}
