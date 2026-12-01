# Unclassified.Expressions

[![NuGet](https://img.shields.io/nuget/v/Unclassified.Expressions.svg)](https://www.nuget.org/packages/Unclassified.Expressions)

A mathematical expression parser and evaluator for .NET. It processes mathematical and logical expressions in the usual infix notation into an abstract syntax tree (AST) and evaluates them, with dynamic typing of numbers and strings, unary and binary operators, parentheses, variables and function calls.

It can be used in interpreters, scripting engines or expression evaluators where structured parsing of input is required. Thanks to its support for variables and functions, it can be integrated with external data in your application.

## Features

- Integer and floating point decimal numbers
- Strings with escape sequences
- Dynamic typing of number and string values
- Numerous unary and binary operators
- Parentheses for grouping of expressions
- Reading and assigning variables
- Function calls with a variable number of lazily evaluated arguments
- Short-circuit evaluation of `&&`, `||` and `??`
- Special references
- Multiple expressions in a multi-line input
- Syntax checking with line and column indication
- Inspection of the tokens and the syntax tree before evaluation
- Native AOT compatible, no package dependencies

## Installation

```
dotnet add package Unclassified.Expressions
```

The library targets .NET 9 and .NET 10.

## Quick start

Parse and evaluate an expression with a variable and a function:

```csharp
using Unclassified.Expressions;

var context = new EvaluationContext();
context.Variables["x"] = 4;
context.Functions["max"] = (count, args) => args.Max(a => a.GetNumber());

var lexer = new Lexer();
var tokens = lexer.Tokenize("max(x, 2) * 3 + 1").First();
var parser = new Parser(tokens);
var ast = parser.ParseExpression();
DoubleOrString result = ast.Evaluate(context);   // 13
```

## Workflow

The expression is specified as a string and first processed by the lexer. The lexer splits the input string into tokens that represent the syntactical elements of the expression. The tokens are stored in a list in the order they appear in the expression. Tokens represent a low-level interpretation of the expression close to the syntax.

The tokens are then processed by the parser that identifies sequences of tokens and combines them into nodes that form the abstract syntax tree (AST). The tree nodes represent the meaning of each part of the expression and do not contain all syntax token elements anymore. They build a hierarchy of operations that allow a structured analysis of the mathematical expression.

The AST nodes then allow evaluating the node and recursively all nodes they contain, eventually resulting in a result value of the expression.

This multi-step approach also allows you to inspect the expression and find used or set variables and potentially prepare auxiliary data or validate function calls and their arguments count. Inspection is possible both on the tokens and AST level, depending on your needs, by iterating the list of tokens from `Lexer.Tokenize()` or calling `AstNode.TraverseNodes()`, respectively. The list of tokens may also be changed before it is passed to the parser, for example to insert a variable in front of an expression that starts with an operator. `Parser.IsBinaryOperator()` tells whether the value of an operator token is a binary operator; `-` is both a binary and a unary operator. The parser applies the same syntax rules to a changed list as to the lexer's output. A token that the application creates without a position has the default `LineCol` of line 0, column 0, which then appears in its node and in error messages about it.

### Multi-line input

The input string for the lexer can contain multiple expressions, separated by line breaks. The tokens of each expression go into their own list of tokens and the lexer returns all of these lists. Line breaks that occur while there are unclosed parentheses are ignored.

Each of these expressions (as a list of tokens) can then be evaluated sequentially, using the same context to allow using variables that were set in a previous expression:

```csharp
string input = "a = 2\nb = a * 3\na + b";
var lexer = new Lexer();
var tokenLists = lexer.Tokenize(input);
var context = new EvaluationContext();
var lastResult = DoubleOrString.Null;
foreach (var tokens in tokenLists)
{
	var parser = new Parser(tokens);
	var ast = parser.ParseExpression();
	lastResult = ast.Evaluate(context);
}
// lastResult is 8
```

## Data types

The resulting data type of any expression can be either a number or a string, depending on its input values. Both are represented by the `DoubleOrString` struct, which can also hold the null value.

Numbers are represented as double-precision floating point numbers like the number type in JavaScript. They can losslessly store integer numbers of up to 2<sup>53</sup> - 1. Decimal numbers are precise to at least 15 digits. Numbers must be written in decimal form; exponential notation is currently not supported. A number is written without a sign; a `-` before it is the negation operator, also without a space.

Positive and negative infinity are numbers as well. A calculation that is too large for a double, like `10 ** 400`, results in infinity, and so does a nonzero number divided by zero. Infinity is written as the text "Infinity" or "-Infinity", which parses back as a number, as does "Infinity" in any letter case and a numeric string too large for a double, like "1e400". An application that does not accept an infinite result can check for it with `DoubleOrString.IsInfiniteNumber`, or accept only `IsFiniteNumber`. NaN ("not a number") is no value of its own, because it marks a value without a number internally. A calculation whose result would be NaN, like `10 ** 400 - 10 ** 400`, `(-1) ** 0.5` or `0 / 0`, is an error at the position of its operator. A NaN that the application passes in as a value or returns from a function is the null value, and the text "NaN" is a string.

Bitwise operators work on 32-bit signed integers like in JavaScript: the fraction of a number is cut off, a number outside the 32-bit range keeps only its low 32 bits, and infinity counts as 0. Shift operators only use the low 5 bits of the shift count.

Strings are enclosed in double quotes. The backslash starts an escape sequence.

| Sequence | Codepoint | Description |
|----------|-----------|-------------|
| `\e`     | U+001B    | Escape
| `\n`     | U+000A    | Newline
| `\r`     | U+000D    | Carriage return
| `\t`     | U+0009    | Horizontal tab
| `\"`     | U+0022    | Double quotation mark
| `\\`     | U+005C    | Backslash
| `\x00`   |           | 8 bit hex codepoint
| `\u0000` |           | 16 bit hex codepoint

`\x` requires exactly 2 and `\u` exactly 4 hex digits. Any other escape sequence is an error when the string is evaluated.

A string that contains a number, with a point or a comma as decimal separator, is a numeric string. It counts as a number where only a number makes sense and keeps its original text where a string is used. Comparisons treat two values as numbers if both are numbers or numeric strings, and otherwise compare them as text.

Boolean results are the numbers 1 (true) and 0 (false). A value counts as true if it is a number other than 0 or a non-empty string. `DoubleOrString.Convert` turns a .NET `bool`, also in a JSON node, into the number 1 or 0 as well.

## Binary operators and precedence

Operators largely follow the [C# language specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/#operator-precedence) with a few additions borrowed from other languages and deviations required by the dynamic typing nature of this parser.

| Precedence | Operator | Description |
|------------|----------|-------------|
| 1          | `**`     | Raise to power (not in C#, from JavaScript)
| 2          | `*`      | Arithmetic multiplication or string repetition (string repetition not in C#)
| 2          | `/`      | Arithmetic floating point division
| 2          | `//`     | Arithmetic integer floor division (not in C#, from Python)
| 2          | `%`      | Division remainder of `//` (different in C#, from Python)
| 3          | `+`      | Arithmetic addition
| 3          | `-`      | Arithmetic subtraction
| 4          | `..`     | String concatenation (not in C#, from Lua)
| 5          | `<<`     | Bitwise left-shift
| 5          | `>>`     | Bitwise right-shift
| 6          | `>`      | "Greater than" comparison
| 6          | `>=`     | "Greater than or equal" comparison
| 6          | `<`      | "Less than" comparison
| 6          | `<=`     | "Less than or equal" comparison
| 7          | `==`     | Equality comparison
| 7          | `!=`     | Inequality comparison
| 8          | `&`      | Bitwise AND
| 9          | `^`      | Bitwise XOR
| 10         | `\|`     | Bitwise OR
| 11         | `&&`     | Conditional logic AND (boolean evaluation)
| 12         | `^^`     | Conditional logic XOR (boolean evaluation, different in C#)
| 13         | `\|\|`   | Conditional logic OR (boolean evaluation)
| 14         | `??`     | Coalescing

Binary operators of the same precedence group from left to right, so `10 - 4 - 3` is `(10 - 4) - 3`. The `**` operator groups from right to left, like in JavaScript, so `2 ** 3 ** 2` is `2 ** (3 ** 2)`. Assignments also group from right to left, so `a = b = 5` assigns 5 to both variables.

The operators `&&`, `||` and `??` evaluate their right operand only if the left operand does not already decide the result, like in C#: `&&` skips it if the left operand is false, `||` skips it if the left operand is true, and `??` skips it if the left operand is not null. An error in a skipped operand, such as a failing function call, does not fail the evaluation. All other binary operators evaluate both operands.

The `+` operator only adds numbers, so `"1" + "2"` is 3, and a string that is no number is an error, as for `-`. The `..` operator always concatenates and results in a string: a numeric string keeps its original text, a number without text is written in the invariant culture, and null counts as an empty string. So `"1" .. "2"` is "12". Since `..` binds weaker than `+` and `-`, `"Total: " .. a + b` adds before it concatenates.

The `//` operator rounds the quotient down, towards negative infinity, and `%` is the remainder that belongs to it, like in Python: `a == (a // b) * b + a % b`, and the remainder has the sign of the divisor. So `-7 // 3` is -3 and `-7 % 3` is 2, where C# and JavaScript give -1 for the remainder. A nonzero number divided by zero with `/` or `//` is infinity with the sign of the quotient, like in JavaScript and Lua. Zero divided by zero, and the remainder `%` of a division by zero, have no number as result and are an error.

The arithmetic and bitwise operators result in null if an operand is null, like the lifted operators of nullable numbers in C# or like SQL: an unknown value stays unknown. This includes the unary `-` and `~`, and is checked before a division by zero. So `n + 1` is null for an undefined variable `n`; write `(n ?? 0) + 1` to start counting at 0. An empty string is no null value and still an error. Comparisons and the boolean operators keep treating null as a value of its own: `null == null` is true, null is not equal to any other value, `null >= null` is true like `null == null`, and null counts as false in `&&`, `||`, `^^` and `!`.

The `*` operator repeats a string if one operand is a string and the other one is a number. The count is rounded to an integer, and a count of zero or less results in an empty string, like in Python. A result longer than 1 048 576 characters (`MultiplyOpNode.MaxRepeatLength`) is an error.

## Unary operators

| Operator | Description |
|----------|-------------|
| `!`      | Boolean negation
| `-`      | Arithmetic negation
| `~`      | Bitwise complement

Unary operators bind stronger than all binary operators, so `-a * b` is `(-a) * b`. Like in JavaScript, a unary operation directly before `**` is a syntax error, because it is unclear whether `-2 ** 2` means `(-2) ** 2` or `-(2 ** 2)`. Write the parentheses that you mean. A unary operation in the exponent is allowed, as in `2 ** -1`.

## Variables

For expression evaluation, variables can be defined in a context class. A variable name can contain any Unicode letter or digit character or an underscore; digits are not allowed as the first character. Variable names are case-sensitive.

Specifying a variable name instead of a number or literal string in the expression results in its currently set value. Undefined variables result in the value `null`.

Expressions can be assigned to a variable, setting its value for subsequent read accesses. New variables are automatically defined on assignment. Multiple variables can be assigned the same value in one expression.

The variables are stored in the `EvaluationContext` class.

## Function calls

For expression evaluation, functions can be defined in a context class. Function names follow the same rules for identifiers as variable names.

Specifying a function name with parentheses and optionally arguments in the expression calls the registered function and results in its return value. The arguments are separated by commas; a missing argument before or after a comma, as in `f(1,)`, is a syntax error.

Functions can have a variable number of arguments. The parser will not check that the arguments match the function. Instead, the registered function receives the number of arguments and a sequence of their values and can decide on its own what to do with them. It may throw an error if it cannot handle the provided input.

The arguments are evaluated lazily: each argument is evaluated when the function first accesses it, and its value is remembered for further accesses. The sequence is an `IReadOnlyList<DoubleOrString>`, so a function can access the arguments by index and skip those it does not need, for example the branches of a conditional function that are not taken. An argument that is never accessed is never evaluated, and an error in it does not fail the evaluation. Enumerating the sequence evaluates the arguments in order as it proceeds.

The functions are registered in the `EvaluationContext` class. Currently there are no functions predefined by the parser.

## Special references

To enable this feature, set `LexerOptions.AllowReferences` to true and pass the options to the `Lexer` constructor.

References currently are integer numbers, prepended by a `$` or `#` character. `$` references can also have a following `!` modifier. This syntax and its handling in the parser is preliminary and subject to change and future customisations.

The references are registered in the `EvaluationContext` class.

## Error handling

Syntax errors in the input throw a `FormatException` from `Lexer.Tokenize` or `Parser.ParseExpression`. A value that an operator cannot use, like a string that is no number for the `/` operator, throws a `FormatException` during evaluation. The message tells the line and column in the input.

Calling an unknown function throws an `ExpressionEvaluationException`, and so does an exception thrown by a function, which is kept as the `InnerException`. The message names the function and its position in the input.

## Customisation

Customisation beyond the `LexerOptions` and `EvaluationContext` classes is currently not possible but may be considered in the future.

## License

MIT license. Copyright Yves Goergen.
