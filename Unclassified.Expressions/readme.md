# Mathematical expression parser and evaluator

This expression parser processes mathematical and logical expressions in the usual infix notation into an abstract syntax tree (AST) and allows their evaluation. It features dynamic typing with numbers and strings, unary and binary operators, parentheses, variables and function calls.

This parser can be used in interpreters, scripting engines, or expression evaluators where structured parsing of input is required. Thanks to its support for variables and functions, it can be integrated with external data in your application.

## Syntax features

* Integer and floating point decimal numbers
* Strings with escape sequences
* Dynamic typing of number and string values
* Numerous unary and binary operators
* Parentheses for grouping of expressions
* Reading and assigning variables
* Function calls with variable number of arguments
* Special references
* Multiple expressions in a multi-line input
* Syntax checking with line and column indication

## Data types

The resulting data type of any expression can be either a number or a string, depending on its input values.

Numbers are represented as double-precision floating point numbers like the number type in JavaScript. It can losslessly store integer numbers of up to 2<sup>53</sup> − 1. Decimal numbers are precise to at least 15 digits. Numbers must be written in decimal form; exponential notation is currently not supported. Bitwise operators work on 32-bit signed integers (like in JavaScript), with the number being rounded.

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

## Binary operators and precedence

Operators largely follow the [C# language specification](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/#operator-precedence) with a few additions borrowed from other languages and deviations required by the dynamic typing nature of this parser.

| Precedence | Operator | Description |
|------------|----------|-------------|
| 1          | `**`     | Raise to power (not in C#, from Python)
| 2          | `*`      | Arithmetic multiplication or string repetition (string repetition not in C#)
| 2          | `/`      | Arithmetic floating point division
| 2          | `//`     | Arithmetic integer floor division (not in C#, from Python)
| 2          | `%`      | Division remainder
| 3          | `+`      | Arithmetic addition or string concatenation
| 3          | `-`      | Arithmetic subtraction
| 4          | `<<`     | Bitwise left-shift
| 4          | `>>`     | Bitwise right-shift
| 5          | `>`      | "Greater than" comparison
| 5          | `>=`     | "Greater than or equal" comparison
| 5          | `<`      | "Less than" comparison
| 5          | `<=`     | "Less than or equal" comparison
| 6          | `==`     | Equality comparison
| 6          | `!=`     | Inequality comparison
| 7          | `&`      | Bitwise AND
| 8          | `^`      | Bitwise XOR
| 9          | `|`      | Bitwise OR
| 10         | `&&`     | Conditional logic AND (boolean evaluation)
| 11         | `^^`     | Conditional logic XOR  (boolean evaluation, different in C#)
| 12         | `||`     | Conditional logic OR (boolean evaluation)
| 13         | `??`     | Coalescing

The operators `&&`, `||` and `??` evaluate their right operand only if the left operand does not already decide the result, like in C#: `&&` skips it if the left operand is false, `||` skips it if the left operand is true, and `??` skips it if the left operand is not null. An error in a skipped operand, such as a failing function call, does not fail the evaluation. All other binary operators evaluate both operands.

## Unary operators

| Operator | Description |
|----------|-------------|
| `!`      | Boolean negation
| `-`      | Arithmetic negation
| `~`      | Bitwise complement

## Variables

For expression evaluation, variables can be defined in a context class. A variable name can contain any Unicode letter or digit character or an underscore; digits are not allowed as the first character. Variable names are case-sensitive.

Specifying a variable name instead of a number or literal string in the expression results in its currently set value. Undefined variables result in the value `null`.

Expressions can be assigned to a variable, setting its value for subsequent read accesses. New variables are automatically defined on assignment. Multiple variables can be assigned the same value in one expression.

The variables are stored in the `EvaluationContext` class.

## Function calls

For expression evaluation, functions can be defined in a context class. Function names follow the same rules for identifiers as variable names.

Specifying a function name with parentheses and optionally arguments in the expression calls the registered function and results in its return value.

Functions can have a variable number of arguments. The parser will not check that the arguments match the function. Instead, the registered function receives the number of arguments and a sequence of their values and can decide on its own what to do with them. It may throw an error if it cannot handle the provided input.

The arguments are evaluated lazily: each argument is evaluated when the function first accesses it, and its value is remembered for further accesses. The sequence is an `IReadOnlyList<DoubleOrString>`, so a function can access the arguments by index and skip those it does not need, for example the branches of a conditional function that are not taken. An argument that is never accessed is never evaluated, and an error in it does not fail the evaluation. Enumerating the sequence evaluates the arguments in order as it proceeds.

The functions are registered in the `EvaluationContext` class. Currently there are no functions predefined by the parser.

## Special references

To enable this feature, set `LexerOptions.AllowReferences` to true and pass the options to the `Lexer` constructor.

References currently are integer numbers, prepended by a `$` or `#` character. `$` references can also have a following `!` modifier. This syntax and its handling in the parser is preliminary and subject to change and future customisations.

The references are registered in the `EvaluationContext` class.

## Workflow

The expression is specified as a string and first processed by the lexer. The lexer splits the input string into tokens that represent the syntactical elements of the expression. The tokens are stored in a list and in the order they appear in the expression. Tokens represent a low-level interpretation of the expression close to the syntax.

The tokens are then processed by the parser that identifies sequences of tokens and combines them into nodes that form the abstract syntax tree (AST). The tree nodes represent the meaning of each part of the expression and do not contain all syntax token elements anymore. They build a hierarchy of operations that allow a structured analysis of the mathematical expression.

The AST nodes then allow evaluating the node and recursively all nodes they contain, eventually resulting in a result value of the expression.

The code for these steps looks like the following:

```cs
string input = "1 + 2 * 3";
var lexer = new Lexer();
var tokens = lexer.Tokenize(input).First();
var parser = new Parser(tokens);
var ast = parser.ParseExpression();
var context = new EvaluationContext();
var result = ast.Evaluate(context);
```

This multi-step approach also allows you to inspect the expression and find used or set variables and potentially prepare auxiliary data or validate function calls and their arguments count. Inspection is possible both on the tokens and AST level, depending on your needs, by iterating the list of tokens from `Lexer.Tokenize()` or calling `AstNode.TraverseNodes()`, respectively.

## Multi-line input

The input string for the lexer can contain multiple expressions, separated by line breaks. The tokens of each expression go into their own list of tokens and the lexer returns all of these lists. Line breaks that occur while there are unclosed parentheses are ignored.

Each of these expressions (as a list of tokens) can then be evaluated sequentially, using the same context to allow using variables that were set in a previous expression.

The code for these steps looks like the following:

```cs
string input = "1 + 2 * 3";
var lexer = new Lexer();
var tokenLists = lexer.Tokenize(input);
var context = new EvaluationContext();
var lastResult = new DoubleOrString(null);
foreach (var tokens in tokenLists)
{
	var parser = new Parser(tokens);
	var ast = parser.ParseExpression();
	lastResult = ast.Evaluate(context);
}
```

## Customisation

Customisation beyond the `LexerOptions` and `EvaluationContext` classes is currently not possible but may be considered in the future.

## License

**MIT license**

Copyright © 2025, Yves Goergen, https://ygoe.de

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and associated documentation files (the “Software”), to deal in the Software without restriction, including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED “AS IS”, WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
