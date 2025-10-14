using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Compiler
{
    class ParserError : Exception
    {
        public static readonly string UnrecognizedStatement = "sentencia desconocida";

        public static readonly string IncompleteSemicolonStatement = "declaracion semicolon incompleta";
        public static readonly string IncompleteParenthesisStatement = "declaracion parentesis incompleta";
        public static readonly string IncompleteArithmeticStatement = "declaracion arithmetic incompleta";

        public static readonly string InvalidIfStatement = "declaracion if invalida";
        public static readonly string InvalidForStatement = "declaracion for invalida";
        public static readonly string InvalidWhileStatement = "declaracion while invalida";
        public static readonly string InvalidInputStatement = "declaracion input invalida";
        public static readonly string InvalidOutputStatement = "declaracion output invalida";
        public static readonly string InvalidCompoundStatement = "declaracion composiscion invalida";
        public static readonly string InvalidParenthesisStatement = "declaracion parentesis invalida";

        public static readonly string InvalidVariableDeclaration = "declaracion variable invalida";
        public static readonly string InvalidEqualityOperator = "operador asignacion invalida";

        private readonly int line;
        private readonly string info;

        public int Line => line;

        public string Info => info;

        public ParserError(int line, string info)
        {
            this.line = line;
            this.info = info;
        }
    }
}
