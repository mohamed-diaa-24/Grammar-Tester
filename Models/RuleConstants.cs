namespace com.calitha.goldparser
{
    enum RuleConstants : int
    {
        RULE_START_GO_END                                                        =  0, // <Start> ::= go <StatementList> end
        RULE_STATEMENTLIST                                                       =  1, // <StatementList> ::= <Statement>
        RULE_STATEMENTLIST2                                                      =  2, // <StatementList> ::= <StatementList> <Statement>
        RULE_STATEMENT                                                           =  3, // <Statement> ::= <DeclarationStmt>
        RULE_STATEMENT2                                                          =  4, // <Statement> ::= <AssignmentStmt>
        RULE_STATEMENT3                                                          =  5, // <Statement> ::= <IfStmt>
        RULE_STATEMENT4                                                          =  6, // <Statement> ::= <ForStmt>
        RULE_STATEMENT5                                                          =  7, // <Statement> ::= <MethodDeclStmt>
        RULE_STATEMENT6                                                          =  8, // <Statement> ::= <MethodCallStmt>
        RULE_DECLARATIONSTMT_LET_ID_SEMI                                         =  9, // <DeclarationStmt> ::= let <Type> Id ';'
        RULE_DECLARATIONSTMT_LET_ID_EQ_SEMI                                      = 10, // <DeclarationStmt> ::= let <Type> Id '=' <Expr> ';'
        RULE_TYPE_INT                                                            = 11, // <Type> ::= int
        RULE_TYPE_FLOAT                                                          = 12, // <Type> ::= float
        RULE_TYPE_STR                                                            = 13, // <Type> ::= str
        RULE_TYPE_BOOL                                                           = 14, // <Type> ::= bool
        RULE_ASSIGNMENTSTMT_SET_ID_EQ_SEMI                                       = 15, // <AssignmentStmt> ::= set Id '=' <Expr> ';'
        RULE_IFSTMT_IF_LPAREN_RPAREN_LBRACE_RBRACE                               = 16, // <IfStmt> ::= if '(' <Condition> ')' '{' <StatementList> '}'
        RULE_IFSTMT_IF_LPAREN_RPAREN_LBRACE_RBRACE_ELSE_LBRACE_RBRACE            = 17, // <IfStmt> ::= if '(' <Condition> ')' '{' <StatementList> '}' else '{' <StatementList> '}'
        RULE_CONDITION                                                           = 18, // <Condition> ::= <Expr> <CompareOp> <Expr>
        RULE_COMPAREOP_EQEQ                                                      = 19, // <CompareOp> ::= '=='
        RULE_COMPAREOP_EXCLAMEQ                                                  = 20, // <CompareOp> ::= '!='
        RULE_COMPAREOP_LT                                                        = 21, // <CompareOp> ::= '<'
        RULE_COMPAREOP_GT                                                        = 22, // <CompareOp> ::= '>'
        RULE_COMPAREOP_LTEQ                                                      = 23, // <CompareOp> ::= '<='
        RULE_COMPAREOP_GTEQ                                                      = 24, // <CompareOp> ::= '>='
        RULE_FORSTMT                                                             = 25, // <ForStmt> ::= <For>
        RULE_FORSTMT2                                                            = 26, // <ForStmt> ::= <ForRange>
        RULE_FOR_FOR_LPAREN_SET_ID_EQ_SEMI_SEMI_ID_PLUSPLUS_RPAREN_LBRACE_RBRACE = 27, // <For> ::= for '(' set Id '=' <Expr> ';' <Condition> ';' Id '++' ')' '{' <StatementList> '}'
        RULE_FORRANGE_FOR_ID_IN_RANGE_LPAREN_RPAREN_LBRACE_RBRACE                = 28, // <ForRange> ::= for Id in range '(' <Expr> ')' '{' <StatementList> '}'
        RULE_METHODDECLSTMT_DEF_ID_LPAREN_RPAREN_LBRACE_RBRACE                   = 29, // <MethodDeclStmt> ::= def Id '(' <Params> ')' '{' <StatementList> '}'
        RULE_METHODDECLSTMT_DEF_ID_LPAREN_RPAREN_LBRACE_RBRACE2                  = 30, // <MethodDeclStmt> ::= def Id '(' ')' '{' <StatementList> '}'
        RULE_PARAMS                                                              = 31, // <Params> ::= <Param>
        RULE_PARAMS_COMMA                                                        = 32, // <Params> ::= <Params> ',' <Param>
        RULE_PARAM_ID                                                            = 33, // <Param> ::= <Type> Id
        RULE_METHODCALLSTMT_CALL_ID_LPAREN_RPAREN_SEMI                           = 34, // <MethodCallStmt> ::= call Id '(' <Args> ')' ';'
        RULE_METHODCALLSTMT_CALL_ID_LPAREN_RPAREN_SEMI2                          = 35, // <MethodCallStmt> ::= call Id '(' ')' ';'
        RULE_ARGS                                                                = 36, // <Args> ::= <Expr>
        RULE_ARGS_COMMA                                                          = 37, // <Args> ::= <Args> ',' <Expr>
        RULE_EXPR_PLUS                                                           = 38, // <Expr> ::= <Expr> '+' <Term>
        RULE_EXPR_MINUS                                                          = 39, // <Expr> ::= <Expr> '-' <Term>
        RULE_EXPR                                                                = 40, // <Expr> ::= <Term>
        RULE_TERM_TIMES                                                          = 41, // <Term> ::= <Term> '*' <Factor>
        RULE_TERM_DIV                                                            = 42, // <Term> ::= <Term> '/' <Factor>
        RULE_TERM                                                                = 43, // <Term> ::= <Factor>
        RULE_FACTOR_NUMBER                                                       = 44, // <Factor> ::= Number
        RULE_FACTOR_STRINGLIT                                                    = 45, // <Factor> ::= StringLit
        RULE_FACTOR_BOOLLIT                                                      = 46, // <Factor> ::= BoolLit
        RULE_FACTOR_ID                                                           = 47, // <Factor> ::= Id
        RULE_FACTOR_LPAREN_RPAREN                                                = 48  // <Factor> ::= '(' <Expr> ')'
    };
}