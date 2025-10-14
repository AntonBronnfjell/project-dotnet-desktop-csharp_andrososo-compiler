using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Compiler
{
    class Parser
    {
        #region Global

        private List<Token> tokenList;
        private SyntaxTreeNode root = null;
        private ParserError parserError = null;
        private bool hasError = false;
        public bool HasError => hasError;

        public DataTable TableError;
        public string SyntaxTree;

        #endregion

        #region Constructor

        public Parser(List<Token> tokenList)
        {
            this.tokenList = tokenList;
            bool isEmpty = !tokenList.Any();
            if (!isEmpty)
            {
                ParseTokenList();
            }
            if (hasError)
            {
                TableError = Printer.PrintParserError(parserError);
            }
            else if (root != null)
            {
                SyntaxTree = Printer.PrintSyntaxTree(root);
            }
        }

        #endregion

        #region Nodes

        public SyntaxTreeNode RetrieveSyntaxTree()
        {
            return root;
        }

        private void ParseTokenList()
        {
            List<Token>.Enumerator enumerator = tokenList.GetEnumerator();
            {
                try
                {
                    root = CreateProgram(ref enumerator);
                }
                catch (ParserError e)
                {
                    parserError = e;
                    hasError = true;
                }
            }
        }

        private static bool JudgeAndAssign(out SyntaxTreeNode destination, SyntaxTreeNode source)
        {
            return (destination = source) != null;
        }

        #endregion

        #region Matchs

        private static bool MatchLeftBrace(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Boundary) && enumerator.Current.Value.Equals("{"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchRightBrace(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Boundary) && enumerator.Current.Value.Equals("}"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchLeftParenthese(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Boundary) && enumerator.Current.Value.Equals("("))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchRightParenthese(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Boundary) && enumerator.Current.Value.Equals(")"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchSemicolon(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Boundary) && enumerator.Current.Value.Equals(";"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchIf(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Keyword) && enumerator.Current.Value.Equals("if"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchFor(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Keyword) && enumerator.Current.Value.Equals("for"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchElse(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Keyword) && enumerator.Current.Value.Equals("else"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchWhile(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Keyword) && enumerator.Current.Value.Equals("while"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchInput(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Keyword) && enumerator.Current.Value.Equals("input"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        private static bool MatchOutput(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Keyword) && enumerator.Current.Value.Equals("output"))
            {
                return true;
            }
            else
            {
                enumerator = initialEnumerator;
                return false;
            }
        }

        #endregion

        #region Specifiers

        private static SyntaxTreeNode CreateIntSpecifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.ValueType) && enumerator.Current.Value.Equals("int"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IntSpecifier, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateStringSpecifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.ValueType) && enumerator.Current.Value.Equals("string"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.StringSpecifier, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateBoolSpecifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.ValueType) && enumerator.Current.Value.Equals("bool"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.BoolSpecifier, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateCharSpecifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.ValueType) && enumerator.Current.Value.Equals("char"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.CharSpecifier, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateDoubleSpecifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.ValueType) && enumerator.Current.Value.Equals("double"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DoubleSpecifier, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateTypeSpecifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateIntSpecifier(ref enumerator)) || JudgeAndAssign(out node, CreateStringSpecifier(ref enumerator)) || JudgeAndAssign(out node, CreateBoolSpecifier(ref enumerator)) || JudgeAndAssign(out node, CreateCharSpecifier(ref enumerator)) || JudgeAndAssign(out node, CreateDoubleSpecifier(ref enumerator)))
            {
                childList.Add(node);
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.TypeSpecifier) { ChildList = childList };
            }

            enumerator = initialEnumerator;
            return null;
        }

        #endregion

        #region Identifiers

        private static SyntaxTreeNode CreateIdentifier(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Identifier))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.Identifier, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        #endregion

        #region Constants

        private static SyntaxTreeNode CreateIntConst(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.IntConst))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IntConst, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateDoubleConst(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.DoubleConst))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DoubleConst, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateBoolConst(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.BoolConst))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.BoolConst, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateCharConst(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.CharConst))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.CharConst, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateStringConst(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.StringConst))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.StringConst, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        #endregion

        #region Operators

        private static SyntaxTreeNode CreateOperand(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateIntConst(ref enumerator)) || JudgeAndAssign(out node, CreateDoubleConst(ref enumerator)) || JudgeAndAssign(out node, CreateBoolConst(ref enumerator)) || JudgeAndAssign(out node, CreateCharConst(ref enumerator)) || JudgeAndAssign(out node, CreateStringConst(ref enumerator)) || JudgeAndAssign(out node, CreateIdentifier(ref enumerator))  || JudgeAndAssign(out node, CreateParenthesesExpression(ref enumerator)))
            {
                childList.Add(node);
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.Operand) { ChildList = childList };
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateAssignmentOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AssignmentOperator);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateAddOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("+"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AddOperator);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateSubtractionOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("-"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.SubtractionOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateLessThanOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("<="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.LessThanOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateGreaterThanOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals(">="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.GreaterThanOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateEqualOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("=="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.EqualOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateNotEqualOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("!="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.NotEqualOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateIncrementOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("++"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IncrementOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateDecrementOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("--"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DecrementOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateAndOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("&&"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AndOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateNotOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("!"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.OrOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateOrOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("||"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.OrOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateLessOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("<"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.LesOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateGreaterOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals(">"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.GreaterOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateDivideOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("/"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DivideOperator);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateByOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("*"))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.ByOperator);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateAddAssignmentOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("+="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AddAssignmentOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        private static SyntaxTreeNode CreateSubstractionAssignmentOperator(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            if (enumerator.MoveNext() && enumerator.Current.Type.Equals(SymbolType.Operator) && enumerator.Current.Value.Equals("-="))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.SubstractionAssignmentOperator, enumerator.Current.Value);
            }
            else
            {
                enumerator = initialEnumerator;
                return null;
            }
        }

        #endregion

        #region Expressions

        private static SyntaxTreeNode CreateParenthesesExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (MatchLeftParenthese(ref enumerator))
            {
                if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                {
                    childList.Add(node);
                    if (MatchRightParenthese(ref enumerator))
                    {
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.ParentheseAssignmentExpression) { ChildList = childList };
                    }
                    else
                    {
                        throw new ParserError(enumerator.Current.Line, ParserError.IncompleteParenthesisStatement);
                    }
                }
                else
                {
                    throw new ParserError(enumerator.Current.Line, ParserError.InvalidParenthesisStatement);
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateAddExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateAddOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AddExpression) { ChildList = childList };
                    }
                    else 
                    {
                        throw new ParserError(enumerator.Current.Line, ParserError.IncompleteArithmeticStatement);
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateSubtractionExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateSubtractionOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.SubtractionExprssion) { ChildList = childList };
                    }
                    else
                    {
                        throw new ParserError(enumerator.Current.Line, ParserError.IncompleteArithmeticStatement);
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateLessThanExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateLessThanOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.LessThanExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;

            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateEqualOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.EqualExpression) { ChildList = childList };
                    }
                }
            }
        }

        private static SyntaxTreeNode CreateGreaterThanExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateGreaterThanOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.GreaterThanExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateEqualExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateEqualOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.EqualExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateNotEqualExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateNotEqualOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.NotEqualExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateAssignmentExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateAssignmentOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AssignmentExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateAssignmentExpression(ref enumerator)) 
                || JudgeAndAssign(out node, CreateAddExpression(ref enumerator)) 
                || JudgeAndAssign(out node, CreateSubtractionExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateDivideExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateByExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateParenthesesExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateLessThanExpression(ref enumerator)) 
                || JudgeAndAssign(out node, CreateGreaterThanExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateLessExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateGreaterExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateEqualExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateNotEqualExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateIncrementExpression(ref enumerator)) 
                || JudgeAndAssign(out node, CreateDecrementExpression(ref enumerator)) 
                || JudgeAndAssign(out node, CreateAddAssignmentExpression(ref enumerator)) 
                || JudgeAndAssign(out node, CreateSubstractionAssignmentExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateNotExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateAndExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateOrExpression(ref enumerator))
                || JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.Expression) { ChildList = childList };
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateIncrementExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateIdentifier(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateIncrementOperator(ref enumerator)))
                {
                    childList.Add(node);
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IncrementExpression) { ChildList = childList };
                }
            }
            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateDecrementExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateDecrementOperator(ref enumerator)))
                {
                    childList.Add(node);
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DecrementExpression) { ChildList = childList };
                }
            }
            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateAndExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateAndOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
                    {
                        childList.Add(node);
                        if (JudgeAndAssign(out node, CreateEqualOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateNotEqualOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateLessThanOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateGreaterThanOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateLessOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateGreaterOperator(ref enumerator)))
                        {
                            childList.Add(node);
                            if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                            {
                                childList.Add(node);
                                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.OrExpression) { ChildList = childList };
                            }
                        }
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateOrExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateOrOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
                    {
                        childList.Add(node);
                        if (JudgeAndAssign(out node, CreateEqualOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateNotEqualOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateLessThanOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateGreaterThanOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateLessOperator(ref enumerator))
                            || JudgeAndAssign(out node, CreateGreaterOperator(ref enumerator)))
                        {
                            childList.Add(node);
                            if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                            {
                                childList.Add(node);
                                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.OrExpression) { ChildList = childList };
                            }
                        }
                    }
                }
            }
                
            enumerator = initialEnumerator;
            return null;
        }
        private static SyntaxTreeNode CreateLessExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateLessOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.LesExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateNotExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateNotOperator(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateIdentifier(ref enumerator)) || JudgeAndAssign(out node, CreateOperand(ref enumerator)))
                {
                    childList.Add(node);
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IncrementExpression) { ChildList = childList };
                }
            }
            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateGreaterExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateGreaterOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.GreaterExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateDivideExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateDivideOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DivideExpression) { ChildList = childList };
                    }
                    else
                    {
                        throw new ParserError(enumerator.Current.Line, ParserError.IncompleteArithmeticStatement);
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateByExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateByOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.ByExpression) { ChildList = childList };
                    }
                    else
                    {
                        throw new ParserError(enumerator.Current.Line, ParserError.IncompleteArithmeticStatement);
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateAddAssignmentExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateAddAssignmentOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.AddAssignmentExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateSubstractionAssignmentExpression(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateSubstractionAssignmentOperator(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.SubstractionAssignmentExpression) { ChildList = childList };
                    }
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        #endregion

        #region Declarations

        private static SyntaxTreeNode CreateVariableDeclaration(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateTypeSpecifier(ref enumerator)))
            {
                childList.Add(node);
                if (JudgeAndAssign(out node, CreateIdentifier(ref enumerator)))
                {
                    childList.Add(node);
                    if (JudgeAndAssign(out node, CreateAssignmentOperator(ref enumerator)))
                    {
                        childList.Add(node);
                        if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                        {
                            childList.Add(node);
                            return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.VariableDeclaration) { ChildList = childList };
                        }
                        throw new ParserError(enumerator.Current.Line, ParserError.InvalidVariableDeclaration);
                    }
                    else
                    {
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.VariableDeclaration) { ChildList = childList };
                    }
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidVariableDeclaration);
            }
            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateDeclaration(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateVariableDeclaration(ref enumerator)))
            {
                childList.Add(node);
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.Declaration) { ChildList = childList };
            }

            enumerator = initialEnumerator;
            return null;
        }

        #endregion

        #region Statements

        private static SyntaxTreeNode CreateExpressionStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;

            if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
            {
                childList.Add(node);
                if (MatchSemicolon(ref enumerator))
                {
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.ExpressionStatement) { ChildList = childList };
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateNullStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            if (MatchSemicolon(ref enumerator))
            {
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.NullStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateIfStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            bool ifPassed = false;
            if (MatchIf(ref enumerator))
            {
                if (MatchLeftParenthese(ref enumerator))
                {
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        if (MatchRightParenthese(ref enumerator))
                        {
                            if (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
                            {
                                childList.Add(node);
                                ifPassed = true;
                            }
                        }
                    }
                }

                if (!ifPassed)
                {
                    throw new ParserError(enumerator.Current.Line, ParserError.InvalidIfStatement);
                }
            }


            if (ifPassed)
            {
                if (MatchElse(ref enumerator))
                {
                    if (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
                    {
                        childList.Add(node);
                        return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IfStatement) { ChildList = childList };
                    }
                }
                else
                {
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.IfStatement) { ChildList = childList };
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidIfStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateForStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            bool forPassed = false;
            if (MatchFor(ref enumerator))
            {
                if (MatchLeftParenthese(ref enumerator))
                {
                    if (JudgeAndAssign(out node, CreateVariableDeclaration(ref enumerator)))
                    {
                        if (MatchSemicolon(ref enumerator))
                        {
                            childList.Add(node);
                            if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                            {
                                if (MatchSemicolon(ref enumerator))
                                {
                                    childList.Add(node);
                                    if (JudgeAndAssign(out node, CreateIncrementExpression(ref enumerator)) || JudgeAndAssign(out node, CreateDecrementExpression(ref enumerator)) || JudgeAndAssign(out node, CreateAddAssignmentExpression(ref enumerator)) || JudgeAndAssign(out node, CreateSubstractionAssignmentExpression(ref enumerator)))
                                    {
                                        childList.Add(node);
                                        if (MatchRightParenthese(ref enumerator))
                                        {
                                            if (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
                                            {
                                                childList.Add(node);
                                                forPassed = true;
                                            }
                                        }
                                    }
                                }
                                
                            }
                        }
                        
                    }
                }

                if (!forPassed)
                {
                    throw new ParserError(enumerator.Current.Line, ParserError.InvalidForStatement);
                }
            }


            if (forPassed)
            {
                if (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
                {
                    childList.Add(node);
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.ForStatement) { ChildList = childList };
                }

                else
                {
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.ForStatement) { ChildList = childList };
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidForStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateWhileStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (MatchWhile(ref enumerator))
            {
                if (MatchLeftParenthese(ref enumerator))
                {
                    if (JudgeAndAssign(out node, CreateExpression(ref enumerator)))
                    {
                        childList.Add(node);
                        if (MatchRightParenthese(ref enumerator))
                        {
                            if (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
                            {
                                childList.Add(node);
                                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.WhileStatement) { ChildList = childList };
                            }
                        }
                    }
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidWhileStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateInputStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (MatchInput(ref enumerator))
            {
                if (MatchLeftParenthese(ref enumerator))
                {
                    if (JudgeAndAssign(out node, CreateIdentifier(ref enumerator)))
                    {
                        childList.Add(node);
                        if (MatchRightParenthese(ref enumerator))
                        {
                            if (MatchSemicolon(ref enumerator))
                            {
                                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.InputStatement) { ChildList = childList };
                            }
                        }
                    }
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidInputStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateOutputStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (MatchOutput(ref enumerator))
            {
                if (MatchLeftParenthese(ref enumerator))
                {
                    if (JudgeAndAssign(out node, CreateOperand(ref enumerator)))
                    {
                        childList.Add(node);
                        if (MatchRightParenthese(ref enumerator))
                        {
                            if (MatchSemicolon(ref enumerator))
                            {
                                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.OutputStatement) { ChildList = childList };
                            }
                        }
                    }
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidOutputStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateDeclarationStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateDeclaration(ref enumerator)))
            {
                childList.Add(node);
                if (MatchSemicolon(ref enumerator))
                {
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.DeclarationStatement) { ChildList = childList };
                }
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (JudgeAndAssign(out node, CreateNullStatement(ref enumerator)) || JudgeAndAssign(out node, CreateExpressionStatement(ref enumerator)) || JudgeAndAssign(out node, CreateIfStatement(ref enumerator)) || JudgeAndAssign(out node, CreateForStatement(ref enumerator)) || JudgeAndAssign(out node, CreateWhileStatement(ref enumerator)) || JudgeAndAssign(out node, CreateInputStatement(ref enumerator)) || JudgeAndAssign(out node, CreateOutputStatement(ref enumerator)) || JudgeAndAssign(out node, CreateDeclarationStatement(ref enumerator)) || JudgeAndAssign(out node, CreateCompoundStatement(ref enumerator)))
            {
                childList.Add(node);
                return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.Statement) { ChildList = childList };
            }

            enumerator = initialEnumerator;
            return null;
        }

        private static SyntaxTreeNode CreateCompoundStatement(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            if (MatchLeftBrace(ref enumerator))
            {
                while (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
                {
                    childList.Add(node);
                }

                if (MatchRightBrace(ref enumerator))
                {
                    return new SyntaxTreeNode(enumerator.Current.Line, SyntaxType.CompoundStatement) { ChildList = childList };
                }
                throw new ParserError(enumerator.Current.Line, ParserError.InvalidCompoundStatement);
            }

            enumerator = initialEnumerator;
            return null;
        }

        #endregion

        #region Initialize

        private static SyntaxTreeNode CreateProgram(ref List<Token>.Enumerator enumerator)
        {
            List<Token>.Enumerator initialEnumerator = enumerator;
            List<SyntaxTreeNode> childList = new List<SyntaxTreeNode>();
            SyntaxTreeNode node;
            while (JudgeAndAssign(out node, CreateStatement(ref enumerator)))
            {
                childList.Add(node);
            }

            List<Token>.Enumerator tmpEnumerator = enumerator;
            if (enumerator.MoveNext())
            {
                throw new ParserError(enumerator.Current.Line, ParserError.UnrecognizedStatement);
                enumerator = initialEnumerator;
                return null;
            }
            else
            {
                return new SyntaxTreeNode(tmpEnumerator.Current.Line, SyntaxType.Program) { ChildList = childList };
            }

        }

        #endregion
    }
}
