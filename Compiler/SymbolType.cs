using System;
using System.Collections.Generic;
using System.Text;

namespace Compiler
{
    abstract class SymbolType
    {
        public static readonly string Keyword = "palabra clave";
        public static readonly string ValueType = "tipo de valor";
        public static readonly string Identifier = "identificador";
        public static readonly string Operator = "operador";
        public static readonly string IntConst = "constante entera";
        public static readonly string DoubleConst = "constante doble";
        public static readonly string StringConst = "constante string";
        public static readonly string CharConst = "constante caracter";
        public static readonly string BoolConst = "constante boleana";
        public static readonly string Boundary = "simbolo de agrupacion";
        public static readonly string SingleLineComment = "comentario de una linea";
        public static readonly string Break = "break";
        public static readonly string IncomStringConst = "constante string incompleta";
        public static readonly string IncomCharConst = "constante caracter incompleta";
        public static readonly string IncomDoubleConst = "constante double incompleta";
        public static readonly string Unknown = "tipo desconocido";
    }
}
