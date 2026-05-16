using System;
using System.Collections.Generic;
using System.Linq;

namespace Parser
{
    internal class Token
    {
        public string Type { get; set; }
        public string Value { get; set; }

        public Token(string type, string value)
        {
            Type = type;
            Value = value;
        }

        public override string ToString()
        {
            return $"<{Type}, {Value}>";
        }
    }

    // Abstract Syntax Tree (AST) Node Classes
    internal abstract class ASTNode
    {
        public abstract void Print(int depth = 0);
        
        protected void PrintIndent(int depth, string text)
        {
            Console.WriteLine(new string(' ', depth * 2) + text);
        }
    }

    internal class Program : ASTNode
    {
        public FunctionDeclaration Main { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, "PROGRAM");
            Main?.Print(depth + 1);
        }
    }

    internal class FunctionDeclaration : ASTNode
    {
        public string ReturnType { get; set; }
        public string Name { get; set; }
        public List<Parameter> Parameters { get; set; } = new();
        public Block Body { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"FUNCTION_DECLARATION (Type: {ReturnType}, Name: {Name})");
            if (Parameters.Count > 0)
            {
                PrintIndent(depth + 1, "PARAMETERS");
                foreach (var param in Parameters)
                {
                    param.Print(depth + 2);
                }
            }
            Body?.Print(depth + 1);
        }
    }

    internal class Parameter : ASTNode
    {
        public string Type { get; set; }
        public string Name { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"PARAMETER (Type: {Type}, Name: {Name})");
        }
    }

    internal class Block : ASTNode
    {
        public List<Statement> Statements { get; set; } = new();

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, "BLOCK");
            foreach (var stmt in Statements)
            {
                stmt?.Print(depth + 1);
            }
        }
    }

    // Statement Types
    internal abstract class Statement : ASTNode { }

    internal class DeclarationStatement : Statement
    {
        public string Type { get; set; }
        public List<string> Variables { get; set; } = new();

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"DECLARATION (Type: {Type})");
            foreach (var var in Variables)
            {
                PrintIndent(depth + 1, $"VARIABLE: {var}");
            }
        }
    }

    internal class AssignmentStatement : Statement
    {
        public string Variable { get; set; }
        public Expression Value { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"ASSIGNMENT (Variable: {Variable})");
            Value?.Print(depth + 1);
        }
    }

    internal class IfStatement : Statement
    {
        public Expression Condition { get; set; }
        public Block ThenBlock { get; set; }
        public Block ElseBlock { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, "IF_STATEMENT");
            PrintIndent(depth + 1, "CONDITION");
            Condition?.Print(depth + 2);
            PrintIndent(depth + 1, "THEN");
            ThenBlock?.Print(depth + 2);
            if (ElseBlock != null)
            {
                PrintIndent(depth + 1, "ELSE");
                ElseBlock?.Print(depth + 2);
            }
        }
    }

    internal class ReturnStatement : Statement
    {
        public Expression Value { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, "RETURN_STATEMENT");
            Value?.Print(depth + 1);
        }
    }

    // Expression Types
    internal abstract class Expression : ASTNode { }

    internal class BinaryExpression : Expression
    {
        public Expression Left { get; set; }
        public string Operator { get; set; }
        public Expression Right { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"BINARY_EXPRESSION (Operator: {Operator})");
            PrintIndent(depth + 1, "LEFT");
            Left?.Print(depth + 2);
            PrintIndent(depth + 1, "RIGHT");
            Right?.Print(depth + 2);
        }
    }

    internal class UnaryExpression : Expression
    {
        public string Operator { get; set; }
        public Expression Operand { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"UNARY_EXPRESSION (Operator: {Operator})");
            Operand?.Print(depth + 1);
        }
    }

    internal class Literal : Expression
    {
        public string Type { get; set; }
        public string Value { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"LITERAL (Type: {Type}, Value: {Value})");
        }
    }

    internal class Identifier : Expression
    {
        public string Name { get; set; }

        public override void Print(int depth = 0)
        {
            PrintIndent(depth, $"IDENTIFIER ({Name})");
        }
    }

    // PARSER CLASS
    internal class ParserEngine
    {
        private List<Token> tokens;
        private int currentPosition = 0;

        public ParserEngine(List<Token> tokenList)
        {
            tokens = tokenList;
        }

        // ===== PARSER UTILITIES =====
        private Token CurrentToken => 
            currentPosition < tokens.Count ? tokens[currentPosition] : null;

        private Token Peek(int offset = 1)
        {
            int pos = currentPosition + offset;
            return pos < tokens.Count ? tokens[pos] : null;
        }

        private void Advance()
        {
            if (currentPosition < tokens.Count)
                currentPosition++;
        }

        private void Match(string expectedType, string expectedValue = null)
        {
            if (CurrentToken == null)
                throw new ParseException($"Expected {expectedType}, but reached end of input");

            if (CurrentToken.Type != expectedType)
                throw new ParseException($"Expected {expectedType} but found {CurrentToken.Type}");

            if (expectedValue != null && CurrentToken.Value != expectedValue)
                throw new ParseException($"Expected '{expectedValue}' but found '{CurrentToken.Value}'");

            Advance();
        }

        private bool Check(string type, string value = null)
        {
            if (CurrentToken == null) return false;
            if (CurrentToken.Type != type) return false;
            if (value != null && CurrentToken.Value != value) return false;
            return true;
        }

        // ===== MAIN PARSING ENTRY POINT =====
        public Program Parse()
        {
            var program = new Program();
            program.Main = ParseFunctionDeclaration();
            return program;
        }

        // ===== FUNCTION DECLARATION =====
        private FunctionDeclaration ParseFunctionDeclaration()
        {
            var func = new FunctionDeclaration();

            // Parse return type
            if (!Check("KEYWORD"))
                throw new ParseException("Expected return type");

            func.ReturnType = CurrentToken.Value;
            Advance();

            // Parse function name
            if (!Check("IDENTIFIER"))
                throw new ParseException("Expected function name");

            func.Name = CurrentToken.Value;
            Advance();

            // Parse opening parenthesis
            Match("SPECIALCHARACTER", "(");

            // Parse parameters (currently we don't have parameters in the source)
            while (!Check("SPECIALCHARACTER", ")"))
            {
                var param = ParseParameter();
                func.Parameters.Add(param);

                if (Check("SPECIALCHARACTER", ","))
                {
                    Advance();
                }
            }

            Match("SPECIALCHARACTER", ")");

            // Parse function body
            func.Body = ParseBlock();

            return func;
        }

        private Parameter ParseParameter()
        {
            var param = new Parameter();

            if (!Check("KEYWORD"))
                throw new ParseException("Expected parameter type");

            param.Type = CurrentToken.Value;
            Advance();

            if (!Check("IDENTIFIER"))
                throw new ParseException("Expected parameter name");

            param.Name = CurrentToken.Value;
            Advance();

            return param;
        }

        // ===== BLOCK =====
        private Block ParseBlock()
        {
            var block = new Block();

            Match("SPECIALCHARACTER", "{");

            while (!Check("SPECIALCHARACTER", "}"))
            {
                var statement = ParseStatement();
                if (statement != null)
                    block.Statements.Add(statement);
            }

            Match("SPECIALCHARACTER", "}");

            return block;
        }

        // ===== STATEMENTS =====
        private Statement ParseStatement()
        {
            // Declaration statement
            if (Check("KEYWORD") && IsDataType(CurrentToken.Value))
            {
                return ParseDeclarationStatement();
            }

            // If statement
            if (Check("KEYWORD", "if"))
            {
                return ParseIfStatement();
            }

            // Return statement
            if (Check("KEYWORD", "return"))
            {
                return ParseReturnStatement();
            }

            // Assignment statement
            if (Check("IDENTIFIER"))
            {
                return ParseAssignmentStatement();
            }

            throw new ParseException($"Unexpected token: {CurrentToken}");
        }

        private DeclarationStatement ParseDeclarationStatement()
        {
            var decl = new DeclarationStatement();

            decl.Type = CurrentToken.Value;
            Advance();

            // Parse variable list
            do
            {
                if (!Check("IDENTIFIER"))
                    throw new ParseException("Expected identifier");

                decl.Variables.Add(CurrentToken.Value);
                Advance();

                if (Check("SPECIALCHARACTER", ","))
                {
                    Advance();
                }
                else
                {
                    break;
                }
            } while (true);

            Match("SPECIALCHARACTER", ";");

            return decl;
        }

        private IfStatement ParseIfStatement()
        {
            var ifStmt = new IfStatement();

            Match("KEYWORD", "if");
            Match("SPECIALCHARACTER", "(");

            ifStmt.Condition = ParseExpression();

            Match("SPECIALCHARACTER", ")");

            ifStmt.ThenBlock = ParseBlock();

            if (Check("KEYWORD", "else"))
            {
                Advance();
                ifStmt.ElseBlock = ParseBlock();
            }

            return ifStmt;
        }

        private ReturnStatement ParseReturnStatement()
        {
            var retStmt = new ReturnStatement();

            Match("KEYWORD", "return");

            if (!Check("SPECIALCHARACTER", ";"))
            {
                retStmt.Value = ParseExpression();
            }

            Match("SPECIALCHARACTER", ";");

            return retStmt;
        }

        private AssignmentStatement ParseAssignmentStatement()
        {
            var assign = new AssignmentStatement();

            assign.Variable = CurrentToken.Value;
            Advance();

            Match("OPERATOR", "=");

            assign.Value = ParseExpression();

            Match("SPECIALCHARACTER", ";");

            return assign;
        }

        // ===== EXPRESSIONS =====
        private Expression ParseExpression()
        {
            return ParseComparisonExpression();
        }

        private Expression ParseComparisonExpression()
        {
            var left = ParseAdditiveExpression();

            while (Check("OPERATOR", "==") || Check("OPERATOR", "!="))
            {
                var op = CurrentToken.Value;
                Advance();
                var right = ParseAdditiveExpression();
                left = new BinaryExpression { Left = left, Operator = op, Right = right };
            }

            return left;
        }

        private Expression ParseAdditiveExpression()
        {
            var left = ParseMultiplicativeExpression();

            while (Check("OPERATOR", "+") || Check("OPERATOR", "-"))
            {
                var op = CurrentToken.Value;
                Advance();
                var right = ParseMultiplicativeExpression();
                left = new BinaryExpression { Left = left, Operator = op, Right = right };
            }

            return left;
        }

        private Expression ParseMultiplicativeExpression()
        {
            var left = ParseUnaryExpression();

            while (Check("OPERATOR", "*") || Check("OPERATOR", "/"))
            {
                var op = CurrentToken.Value;
                Advance();
                var right = ParseUnaryExpression();
                left = new BinaryExpression { Left = left, Operator = op, Right = right };
            }

            return left;
        }

        private Expression ParseUnaryExpression()
        {
            if (Check("OPERATOR", "-") || Check("OPERATOR", "+"))
            {
                var op = CurrentToken.Value;
                Advance();
                var operand = ParseUnaryExpression();
                return new UnaryExpression { Operator = op, Operand = operand };
            }

            return ParsePrimaryExpression();
        }

        private Expression ParsePrimaryExpression()
        {
            // Number literal
            if (Check("NUMBER"))
            {
                var value = CurrentToken.Value;
                Advance();
                return new Literal { Type = "NUMBER", Value = value };
            }

            // Identifier
            if (Check("IDENTIFIER"))
            {
                var name = CurrentToken.Value;
                Advance();
                return new Identifier { Name = name };
            }

            // Parenthesized expression
            if (Check("SPECIALCHARACTER", "("))
            {
                Advance();
                var expr = ParseExpression();
                Match("SPECIALCHARACTER", ")");
                return expr;
            }

            throw new ParseException($"Unexpected token in expression: {CurrentToken}");
        }

        // ===== HELPERS =====
        private bool IsDataType(string keyword)
        {
            return keyword == "int" || keyword == "float" || keyword == "double" || keyword == "char";
        }
    }

    internal class ParseException : Exception
    {
        public ParseException(string message) : base(message) { }
    }
}
