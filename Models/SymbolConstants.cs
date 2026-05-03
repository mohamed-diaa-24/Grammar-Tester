namespace com.calitha.goldparser
{
    enum SymbolConstants : int
    {
        SYMBOL_EOF             =  0, // (EOF)
        SYMBOL_ERROR           =  1, // (Error)
        SYMBOL_COMMENT         =  2, // Comment
        SYMBOL_WHITESPACE      =  3, // Whitespace
        SYMBOL_MINUS           =  4, // '-'
        SYMBOL_EXCLAMEQ        =  5, // '!='
        SYMBOL_LPAREN          =  6, // '('
        SYMBOL_RPAREN          =  7, // ')'
        SYMBOL_TIMES           =  8, // '*'
        SYMBOL_COMMA           =  9, // ','
        SYMBOL_DIV             = 10, // '/'
        SYMBOL_SEMI            = 11, // ';'
        SYMBOL_LBRACE          = 12, // '{'
        SYMBOL_RBRACE          = 13, // '}'
        SYMBOL_PLUS            = 14, // '+'
        SYMBOL_PLUSPLUS        = 15, // '++'
        SYMBOL_LT              = 16, // '<'
        SYMBOL_LTEQ            = 17, // '<='
        SYMBOL_EQ              = 18, // '='
        SYMBOL_EQEQ            = 19, // '=='
        SYMBOL_GT              = 20, // '>'
        SYMBOL_GTEQ            = 21, // '>='
        SYMBOL_BOOL            = 22, // bool
        SYMBOL_BOOLLIT         = 23, // BoolLit
        SYMBOL_CALL            = 24, // call
        SYMBOL_DEF             = 25, // def
        SYMBOL_ELSE            = 26, // else
        SYMBOL_END             = 27, // end
        SYMBOL_FLOAT           = 28, // float
        SYMBOL_FOR             = 29, // for
        SYMBOL_GO              = 30, // go
        SYMBOL_ID              = 31, // Id
        SYMBOL_IF              = 32, // if
        SYMBOL_IN              = 33, // in
        SYMBOL_INT             = 34, // int
        SYMBOL_LET             = 35, // let
        SYMBOL_NUMBER          = 36, // Number
        SYMBOL_RANGE           = 37, // range
        SYMBOL_SET             = 38, // set
        SYMBOL_STR             = 39, // str
        SYMBOL_STRINGLIT       = 40, // StringLit
        SYMBOL_ARGS            = 41, // <Args>
        SYMBOL_ASSIGNMENTSTMT  = 42, // <AssignmentStmt>
        SYMBOL_COMPAREOP       = 43, // <CompareOp>
        SYMBOL_CONDITION       = 44, // <Condition>
        SYMBOL_DECLARATIONSTMT = 45, // <DeclarationStmt>
        SYMBOL_EXPR            = 46, // <Expr>
        SYMBOL_FACTOR          = 47, // <Factor>
        SYMBOL_FOR2            = 48, // <For>
        SYMBOL_FORRANGE        = 49, // <ForRange>
        SYMBOL_FORSTMT         = 50, // <ForStmt>
        SYMBOL_IFSTMT          = 51, // <IfStmt>
        SYMBOL_METHODCALLSTMT  = 52, // <MethodCallStmt>
        SYMBOL_METHODDECLSTMT  = 53, // <MethodDeclStmt>
        SYMBOL_PARAM           = 54, // <Param>
        SYMBOL_PARAMS          = 55, // <Params>
        SYMBOL_START           = 56, // <Start>
        SYMBOL_STATEMENT       = 57, // <Statement>
        SYMBOL_STATEMENTLIST   = 58, // <StatementList>
        SYMBOL_TERM            = 59, // <Term>
        SYMBOL_TYPE            = 60  // <Type>
    };
}