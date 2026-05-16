using System;
using System.Collections.Generic;

namespace Parser
{
    internal class MainProgram
    {
        static void Main()
        {
            try
            {
                SourceCode sourceCode = new SourceCode();
                string code = sourceCode.sourceCode;

                // SCANNING
                List<Token> tokens = ScannerIntegration.Tokenize(code);
                ScannerIntegration.PrintTokens(tokens);
                // PARSING 
                ParserEngine parser = new ParserEngine(tokens);
                Program ast = parser.Parse();

                Console.WriteLine("*****************  COMPILATION SUCCESSFUL  *****************\n");
                Console.WriteLine("No errors found. Program compiled successfully\n");

            }
            catch (ParseException ex)
            {
                Console.WriteLine("*****************  COMPILATION ERROR  *****************");

                Console.WriteLine($"Error: {ex.Message}");
                Console.ResetColor();

                Environment.Exit(1);
            }
        }
    }
}