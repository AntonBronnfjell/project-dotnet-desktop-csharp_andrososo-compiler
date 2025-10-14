using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Compiler
{
    class SyntaxType
    {
        #region Program
        public static readonly string Program = "program";
        #endregion

        #region Statements
        public static readonly string Statement = "statement";
        public static readonly string CompoundStatement = "compound statement";
        public static readonly string NullStatement = "null statement";
        public static readonly string IfStatement = "if statement";
        public static readonly string ForStatement = "for statement";
        public static readonly string WhileStatement = "while statement";
        public static readonly string InputStatement = "input statement";
        public static readonly string OutputStatement = "output statement";
        public static readonly string ExpressionStatement = "expression statement";
        public static readonly string DeclarationStatement = "declaration statement";
        #endregion

        #region Expressions
        public static readonly string Expression = "expression";
        public static readonly string AssignmentExpression = "assignment expression";
        public static readonly string ParentheseAssignmentExpression = "parenthese assignment expression";
        public static readonly string AddExpression = "add expression";
        public static readonly string SubtractionExprssion = "subtraction expression";
        public static readonly string LessThanExpression = "less than expression";
        public static readonly string GreaterThanExpression = "greater than expression";
        public static readonly string EqualExpression = "equal expression";
        public static readonly string NotEqualExpression = "not equal expression";

        public static readonly string IncrementExpression = "increment expression";
        public static readonly string DecrementExpression = "decrement expression";
        public static readonly string AndExpression = "and expression";
        public static readonly string OrExpression = "or expression";
        public static readonly string LesExpression = "less expression";
        public static readonly string GreaterExpression = "greater expression";
        public static readonly string DivideExpression = "divide expression";
        public static readonly string ByExpression = "by expression";
        public static readonly string AddAssignmentExpression = "add assignment expression";
        public static readonly string SubstractionAssignmentExpression = "substraction assignment expression";
        #endregion

        #region Declarations
        public static readonly string Declaration = "declaration";
        public static readonly string VariableDeclaration = "variable declaration";
        #endregion

        #region Operators
        public static readonly string AssignmentOperator = "assignment operator";
        public static readonly string AddOperator = "add operator";
        public static readonly string SubtractionOperator = "subtraction operator";
        public static readonly string LessThanOperator = "less than operator";
        public static readonly string GreaterThanOperator = "greater than operator";
        public static readonly string EqualOperator = "equal operator";
        public static readonly string NotEqualOperator = "not equal operator";

        public static readonly string IncrementOperator = "increment operator";
        public static readonly string DecrementOperator = "decrement operator";
        public static readonly string AndOperator = "and operator";
        public static readonly string OrOperator = "or operator";
        public static readonly string LesOperator = "less operator";
        public static readonly string GreaterOperator = "greater operator";
        public static readonly string DivideOperator = "divide operator";
        public static readonly string ByOperator = "by operator";
        public static readonly string AddAssignmentOperator = "add assignment operator";
        public static readonly string SubstractionAssignmentOperator = "substraction assignment operator";
        #endregion

        #region Constants
        public static readonly string Operand = "operand";
        public static readonly string IntConst = "integer constant";
        public static readonly string StringConst = "string constant";
        public static readonly string CharConst = "char constant";
        public static readonly string DoubleConst = "double constant";
        public static readonly string BoolConst = "bool constant";
        #endregion

        #region Identifiers
        public static readonly string Identifier = "identifier";
        #endregion

        #region Specifiers
        public static readonly string TypeSpecifier = "type specifier";
        public static readonly string ValueType = "value type";
        public static readonly string IntSpecifier = "integer specifier";
        public static readonly string StringSpecifier = "string specifier";
        public static readonly string CharSpecifier = "char specifier";
        public static readonly string DoubleSpecifier = "double specifier";
        public static readonly string BoolSpecifier = "double specifier";
        #endregion
    }
}
