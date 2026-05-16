using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Parser
{
    internal class SourceCode
    {
        public string sourceCode { get; set; } = @"
                int main() {
                int x, y;
                // This is a single-line comment
                if (x == 42) {
                    /* This is
                       a block
                       comment */
                    x = x - 3;
                } else {
                    y = 3.1; // Another comment
                }
                   return 0;
                }";
    }

    internal class ScannerIntegration
    {
        public static List<Token> Tokenize(string code)
        {
            var tokens = new List<Token>();

            // Remove block comments
            code = Regex.Replace(code, @"/\*.*?\*/", "", RegexOptions.Singleline);
            // Remove line comments
            code = Regex.Replace(code, @"//.*", "");

            // Token definitions with regex patterns
            var tokenDefinitions = new List<(string Name, string Pattern)>
            {
                ("KEYWORD", @"\b(int|if|else|return)\b"),
                ("NUMBER", @"\d+(\.\d+)?"),
                ("IDENTIFIER", @"\b[a-zA-Z_][a-zA-Z0-9_]*\b"),
                ("OPERATOR", @"==|[=\-+*/]"),
                ("SPECIALCHARACTER", @"[(){};,]")
            };

            // Build combined regex pattern with named groups
            string fullPattern = "";
            foreach (var def in tokenDefinitions)
            {
                fullPattern += $"(?<{def.Name}>{def.Pattern})|";
            }
            fullPattern = fullPattern.TrimEnd('|');

            // Scan and collect tokens
            Regex regex = new Regex(fullPattern);
            MatchCollection matches = regex.Matches(code);

            foreach (Match match in matches)
            {
                foreach (var def in tokenDefinitions)
                {
                    if (match.Groups[def.Name].Success)
                    {
                        tokens.Add(new Token(def.Name, match.Value));
                        break;
                    }
                }
            }

            return tokens;
        }

        // Prints all tokens for debugging
        public static void PrintTokens(List<Token> tokens)
        {
            Console.WriteLine("=== TOKENS ===");
            foreach (var token in tokens)
            {
                Console.WriteLine(token);
            }
            Console.WriteLine();
        }
    }
}
