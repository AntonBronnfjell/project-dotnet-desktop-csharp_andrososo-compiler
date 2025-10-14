using System;
using System.Collections.Generic;
using System.Text;

namespace Compiler
{
    class LexAnalyzerError : Exception
    {
        public static readonly string IncomStringConst = "constante string incompleta";
        public static readonly string IncomCharConst = "constante caracter incompleta";
        public static readonly string IncomDoubleConst = "constante double incompleta";
        public static readonly string Unknown = "tipo desconocido";

        public static readonly string InvalidIntConst = "constante int invalida";
        public static readonly string InvalidStringConst = "constante string invalida";
        public static readonly string InvalidCharConst = "constante character invalida";

        private readonly int line;
        private readonly string info;
        private readonly string value;

        public LexAnalyzerError(int line, string info, string value)
        {
            this.line = line;
            this.info = info;
            this.value = value;
        }

        public int Line => line;

        public string Info => info;

        public string Value => value;
    }
}
