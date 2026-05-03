﻿
using System;
using System.Collections.Generic;
using System.IO;
using com.calitha.commons;

namespace com.calitha.goldparser
{

    public class MyParser
    {
        private LALRParser parser;

        public MyParser(string filename)
        {
            FileStream stream = new FileStream(filename,
                                               FileMode.Open,
                                               FileAccess.Read,
                                               FileShare.Read);
            Init(stream);
            stream.Close();
        }

        public MyParser(string baseName, string resourceName)
        {
            byte[] buffer = ResourceUtil.GetByteArrayResource(
                System.Reflection.Assembly.GetExecutingAssembly(),
                baseName,
                resourceName);
            MemoryStream stream = new MemoryStream(buffer);
            Init(stream);
            stream.Close();
        }

        public MyParser(Stream stream)
        {
            Init(stream);
        }

        private void Init(Stream stream)
        {
            CGTReader reader = new CGTReader(stream);
            parser = reader.CreateNewParser();
            parser.TrimReductions = false;
            parser.StoreTokens = LALRParser.StoreTokensMode.NoUserObject;

            parser.OnTokenRead += new LALRParser.TokenReadHandler(TokenReadEvent);
            parser.OnTokenError += new LALRParser.TokenErrorHandler(TokenErrorEvent);
            parser.OnParseError += new LALRParser.ParseErrorHandler(ParseErrorEvent);
        }

        // --- UI integration ---
        private List<string> _errors =
            new List<string>();

        private List<(string Lexeme, string TokenName)> _tokens =
            new List<(string, string)>();

        public bool Parse(string source)
        {
            _errors.Clear();
            _tokens.Clear();
            NonterminalToken token = parser.Parse(source);
            if (token != null && _errors.Count == 0)
            {
                Object obj = CreateObject(token);
                return true;
            }
            return false;
        }

        public IReadOnlyList<string> Errors => _errors;

        public IReadOnlyList<(string Lexeme, string TokenName)> Tokens => _tokens;

        private Object CreateObject(Token token)
        {
            if (token is TerminalToken)
                return CreateObjectFromTerminal((TerminalToken)token);
            else
                return CreateObjectFromNonterminal((NonterminalToken)token);
        }

        private Object CreateObjectFromTerminal(TerminalToken token)
        {
            switch (token.Symbol.Id)
            {
                case (int)SymbolConstants.SYMBOL_EOF:
                    //(EOF)
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_ERROR:
                    //(Error)
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_COMMENT:
                    //Comment
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_WHITESPACE:
                    //Whitespace
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_MINUS:
                    //'-'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_EXCLAMEQ:
                    //'!='
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_LPAREN:
                    //'('
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_RPAREN:
                    //')'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_TIMES:
                    //'*'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_COMMA:
                    //','
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_DIV:
                    //'/'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_SEMI:
                    //';'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_LBRACE:
                    //'{'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_RBRACE:
                    //'}'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_PLUS:
                    //'+'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_PLUSPLUS:
                    //'++'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_LT:
                    //'<'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_LTEQ:
                    //'<='
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_EQ:
                    //'='
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_EQEQ:
                    //'=='
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_GT:
                    //'>'
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_GTEQ:
                    //'>='
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_BOOL:
                    //bool
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_BOOLLIT:
                    //BoolLit
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_CALL:
                    //call
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_DEF:
                    //def
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_ELSE:
                    //else
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_END:
                    //end
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_FLOAT:
                    //float
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_FOR:
                    //for
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_GO:
                    //go
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_ID:
                    //Id
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_IF:
                    //if
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_IN:
                    //in
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_INT:
                    //int
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_LET:
                    //let
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_NUMBER:
                    //Number
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_RANGE:
                    //range
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_SET:
                    //set
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_STR:
                    //str
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_STRINGLIT:
                    //StringLit
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_ARGS:
                    //<Args>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_ASSIGNMENTSTMT:
                    //<AssignmentStmt>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_COMPAREOP:
                    //<CompareOp>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_CONDITION:
                    //<Condition>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_DECLARATIONSTMT:
                    //<DeclarationStmt>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_EXPR:
                    //<Expr>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_FACTOR:
                    //<Factor>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_FOR2:
                    //<For>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_FORRANGE:
                    //<ForRange>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_FORSTMT:
                    //<ForStmt>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_IFSTMT:
                    //<IfStmt>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_METHODCALLSTMT:
                    //<MethodCallStmt>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_METHODDECLSTMT:
                    //<MethodDeclStmt>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_PARAM:
                    //<Param>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_PARAMS:
                    //<Params>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_START:
                    //<Start>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_STATEMENT:
                    //<Statement>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_STATEMENTLIST:
                    //<StatementList>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_TERM:
                    //<Term>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

                case (int)SymbolConstants.SYMBOL_TYPE:
                    //<Type>
                    //todo: Create a new object that corresponds to the symbol
                    return null;

            }
            throw new SymbolException("Unknown symbol");
        }

        public Object CreateObjectFromNonterminal(NonterminalToken token)
        {
            switch (token.Rule.Id)
            {
                case (int)RuleConstants.RULE_START_GO_END:
                    //<Start> ::= go <StatementList> end
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENTLIST:
                    //<StatementList> ::= <Statement>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENTLIST2:
                    //<StatementList> ::= <StatementList> <Statement>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENT:
                    //<Statement> ::= <DeclarationStmt>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENT2:
                    //<Statement> ::= <AssignmentStmt>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENT3:
                    //<Statement> ::= <IfStmt>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENT4:
                    //<Statement> ::= <ForStmt>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENT5:
                    //<Statement> ::= <MethodDeclStmt>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_STATEMENT6:
                    //<Statement> ::= <MethodCallStmt>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_DECLARATIONSTMT_LET_ID_SEMI:
                    //<DeclarationStmt> ::= let <Type> Id ';'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_DECLARATIONSTMT_LET_ID_EQ_SEMI:
                    //<DeclarationStmt> ::= let <Type> Id '=' <Expr> ';'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TYPE_INT:
                    //<Type> ::= int
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TYPE_FLOAT:
                    //<Type> ::= float
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TYPE_STR:
                    //<Type> ::= str
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TYPE_BOOL:
                    //<Type> ::= bool
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_ASSIGNMENTSTMT_SET_ID_EQ_SEMI:
                    //<AssignmentStmt> ::= set Id '=' <Expr> ';'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_IFSTMT_IF_LPAREN_RPAREN_LBRACE_RBRACE:
                    //<IfStmt> ::= if '(' <Condition> ')' '{' <StatementList> '}'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_IFSTMT_IF_LPAREN_RPAREN_LBRACE_RBRACE_ELSE_LBRACE_RBRACE:
                    //<IfStmt> ::= if '(' <Condition> ')' '{' <StatementList> '}' else '{' <StatementList> '}'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_CONDITION:
                    //<Condition> ::= <Expr> <CompareOp> <Expr>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_COMPAREOP_EQEQ:
                    //<CompareOp> ::= '=='
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_COMPAREOP_EXCLAMEQ:
                    //<CompareOp> ::= '!='
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_COMPAREOP_LT:
                    //<CompareOp> ::= '<'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_COMPAREOP_GT:
                    //<CompareOp> ::= '>'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_COMPAREOP_LTEQ:
                    //<CompareOp> ::= '<='
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_COMPAREOP_GTEQ:
                    //<CompareOp> ::= '>='
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FORSTMT:
                    //<ForStmt> ::= <For>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FORSTMT2:
                    //<ForStmt> ::= <ForRange>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FOR_FOR_LPAREN_SET_ID_EQ_SEMI_SEMI_ID_PLUSPLUS_RPAREN_LBRACE_RBRACE:
                    //<For> ::= for '(' set Id '=' <Expr> ';' <Condition> ';' Id '++' ')' '{' <StatementList> '}'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FORRANGE_FOR_ID_IN_RANGE_LPAREN_RPAREN_LBRACE_RBRACE:
                    //<ForRange> ::= for Id in range '(' <Expr> ')' '{' <StatementList> '}'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_METHODDECLSTMT_DEF_ID_LPAREN_RPAREN_LBRACE_RBRACE:
                    //<MethodDeclStmt> ::= def Id '(' <Params> ')' '{' <StatementList> '}'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_METHODDECLSTMT_DEF_ID_LPAREN_RPAREN_LBRACE_RBRACE2:
                    //<MethodDeclStmt> ::= def Id '(' ')' '{' <StatementList> '}'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_PARAMS:
                    //<Params> ::= <Param>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_PARAMS_COMMA:
                    //<Params> ::= <Params> ',' <Param>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_PARAM_ID:
                    //<Param> ::= <Type> Id
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_METHODCALLSTMT_CALL_ID_LPAREN_RPAREN_SEMI:
                    //<MethodCallStmt> ::= call Id '(' <Args> ')' ';'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_METHODCALLSTMT_CALL_ID_LPAREN_RPAREN_SEMI2:
                    //<MethodCallStmt> ::= call Id '(' ')' ';'
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_ARGS:
                    //<Args> ::= <Expr>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_ARGS_COMMA:
                    //<Args> ::= <Args> ',' <Expr>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_EXPR_PLUS:
                    //<Expr> ::= <Expr> '+' <Term>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_EXPR_MINUS:
                    //<Expr> ::= <Expr> '-' <Term>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_EXPR:
                    //<Expr> ::= <Term>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TERM_TIMES:
                    //<Term> ::= <Term> '*' <Factor>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TERM_DIV:
                    //<Term> ::= <Term> '/' <Factor>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_TERM:
                    //<Term> ::= <Factor>
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FACTOR_NUMBER:
                    //<Factor> ::= Number
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FACTOR_STRINGLIT:
                    //<Factor> ::= StringLit
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FACTOR_BOOLLIT:
                    //<Factor> ::= BoolLit
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FACTOR_ID:
                    //<Factor> ::= Id
                    //todo: Create a new object using the stored tokens.
                    return null;

                case (int)RuleConstants.RULE_FACTOR_LPAREN_RPAREN:
                    //<Factor> ::= '(' <Expr> ')'
                    //todo: Create a new object using the stored tokens.
                    return null;

            }
            throw new RuleException("Unknown rule");
        }



        private void TokenErrorEvent(LALRParser parser, TokenErrorEventArgs args)
        {
            string message = "Token error with input: '" + args.Token.ToString() + "'";
            _errors.Add(message);
        }

        private void ParseErrorEvent(LALRParser parser, ParseErrorEventArgs args)
        {
            string message1 = "Parse error caused by token: '" + args.UnexpectedToken.ToString() + "'" + "in line : " + args.UnexpectedToken.Location.LineNr;
            _errors.Add(message1);
            string message2 = "Expected Token : " + args.ExpectedTokens.ToString();
            _errors.Add(message2);

        }
        private void TokenReadEvent(LALRParser parser, TokenReadEventArgs args)
        {
            string lexeme  = args.Token.ToString();
            string tokName = ((SymbolConstants)args.Token.Symbol.Id).ToString();
            _tokens.Add((lexeme, tokName));
        }

    }
}