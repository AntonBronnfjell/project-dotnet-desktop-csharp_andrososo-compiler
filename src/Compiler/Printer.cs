using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace Compiler
{
    class Printer
    {
        public static DataTable PrintWordList(List<Word> wordList)
        {
            DataTable dataTableWord = new DataTable();
            dataTableWord.Columns.AddRange(new DataColumn[] {
                new DataColumn("Linea", typeof(int)),
                new DataColumn("EsValida", typeof(bool)),
                new DataColumn("Tipo", typeof(string)),
                new DataColumn("Valor", typeof(string))
            });
            foreach (var word in wordList)
            {
                dataTableWord.Rows.Add(word.Line, word.IsValid, word.Type, word.Value);
            }
            return dataTableWord;
        }

        public static DataTable PrintTokenList(List<Token> tokenList)
        {
            DataTable dataTableToken = new DataTable();
            dataTableToken.Columns.AddRange(new DataColumn[] {
                new DataColumn("Linea", typeof(int)),
                new DataColumn("Tipo", typeof(string)),
                new DataColumn("Lexema", typeof(string))
            });
            foreach (var token in tokenList)
            {
                dataTableToken.Rows.Add(token.Line, token.Type, token.Raw);

            }
            return dataTableToken;
        }

        public static DataTable PrintLexAnalyzerErrorList(List<LexAnalyzerError> lexAnalyzerError)
        {
            DataTable dataTableError = new DataTable();
            dataTableError.Columns.AddRange(new DataColumn[] {
                new DataColumn("Linea", typeof(int)),
                new DataColumn("Info", typeof(string)),
                new DataColumn("Valor", typeof(string))
            });
            foreach (var textError in lexAnalyzerError)
            {
                dataTableError.Rows.Add(textError.Line, textError.Info, textError.Value);
            }
            return dataTableError;
        }

        private static string PrintSyntaxTree(SyntaxTreeNode root, int tabCount)
        {
            string SyntaxTree = "";
            for (int i = 0; i < tabCount; i++)
            {
                SyntaxTree += "    ";
            }
            SyntaxTree += string.Format("{0}\r\n", root.Type);
            if (root.ChildList != null)
            {
                foreach (var syntaxTreeNode in root.ChildList)
                {
                    SyntaxTree += PrintSyntaxTree(syntaxTreeNode, tabCount + 1);
                }
            }
            else
            {
                return SyntaxTree;
            }
            return SyntaxTree;
        }

        public static string PrintSyntaxTree(SyntaxTreeNode root)
        {
             return PrintSyntaxTree(root, 0);
        }

        public static DataTable PrintParserError(ParserError parserError)
        {
            DataTable dataTableError = new DataTable();
            dataTableError.Columns.AddRange(new DataColumn[] {
                new DataColumn("Linea", typeof(int)),
                new DataColumn("Info", typeof(string)),
            });
            dataTableError.Rows.Add(parserError.Line, parserError.Info);
            return dataTableError;
        }
    }
}
