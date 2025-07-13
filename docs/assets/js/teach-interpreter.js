/**
 * Teach Programming Language - Browser Interpreter
 * Phase 2: Interactive Features Implementation
 * 
 * This is a complete JavaScript implementation of the Teach programming language
 * designed to run in the browser for interactive documentation and learning.
 */

// Token types
const TokenType = {
    IDENTIFIER: 'IDENTIFIER',
    NUMBER: 'NUMBER',
    STRING: 'STRING',
    KEYWORD: 'KEYWORD',
    OPERATOR: 'OPERATOR',
    LEFT_PAREN: 'LEFT_PAREN',
    RIGHT_PAREN: 'RIGHT_PAREN',
    LEFT_BRACE: 'LEFT_BRACE',
    RIGHT_BRACE: 'RIGHT_BRACE',
    LEFT_BRACKET: 'LEFT_BRACKET',
    RIGHT_BRACKET: 'RIGHT_BRACKET',
    SEMICOLON: 'SEMICOLON',
    COMMA: 'COMMA',
    COLON: 'COLON',
    NEWLINE: 'NEWLINE',
    COMMENT: 'COMMENT',
    EOF: 'EOF'
};

// Keywords
const keywords = new Set([
    'function', 'if', 'else', 'while', 'for', 'return', 
    'true', 'false', 'let', 'var'
]);

// Operators
const operators = new Set([
    '+', '-', '*', '/', '=', '==', '!=', 
    '<', '>', '<=', '>=', '&&', '||', '!'
]);

// Token class
class Token {
    constructor(type, value, line = 1, column = 1) {
        this.type = type;
        this.value = value;
        this.line = line;
        this.column = column;
    }
}

// Lexer class
class Lexer {
    constructor(source) {
        this.source = source;
        this.pos = 0;
        this.line = 1;
        this.column = 1;
        this.tokens = [];
    }

    currentChar() {
        if (this.pos >= this.source.length) return null;
        return this.source[this.pos];
    }

    peek(offset = 1) {
        const pos = this.pos + offset;
        if (pos >= this.source.length) return null;
        return this.source[pos];
    }

    advance() {
        if (this.pos < this.source.length) {
            if (this.source[this.pos] === '\n') {
                this.line++;
                this.column = 1;
            } else {
                this.column++;
            }
            this.pos++;
        }
    }

    skipWhitespace() {
        while (this.currentChar() && /\s/.test(this.currentChar()) && this.currentChar() !== '\n') {
            this.advance();
        }
    }

    readNumber() {
        let value = '';
        let startColumn = this.column;
        
        while (this.currentChar() && /\d/.test(this.currentChar())) {
            value += this.currentChar();
            this.advance();
        }
        
        if (this.currentChar() === '.') {
            value += this.currentChar();
            this.advance();
            while (this.currentChar() && /\d/.test(this.currentChar())) {
                value += this.currentChar();
                this.advance();
            }
        }
        
        return new Token(TokenType.NUMBER, parseFloat(value), this.line, startColumn);
    }

    readString() {
        let value = '';
        let startColumn = this.column;
        this.advance(); // Skip opening quote
        
        while (this.currentChar() && this.currentChar() !== '"') {
            if (this.currentChar() === '\\') {
                this.advance();
                const escaped = this.currentChar();
                switch (escaped) {
                    case 'n': value += '\n'; break;
                    case 't': value += '\t'; break;
                    case 'r': value += '\r'; break;
                    case '\\': value += '\\'; break;
                    case '"': value += '"'; break;
                    default: value += escaped; break;
                }
            } else {
                value += this.currentChar();
            }
            this.advance();
        }
        
        if (this.currentChar() === '"') {
            this.advance(); // Skip closing quote
        } else {
            throw new Error(`Unterminated string at line ${this.line}, column ${startColumn}`);
        }
        
        return new Token(TokenType.STRING, value, this.line, startColumn);
    }

    readIdentifier() {
        let value = '';
        let startColumn = this.column;
        
        while (this.currentChar() && /[a-zA-Z0-9_]/.test(this.currentChar())) {
            value += this.currentChar();
            this.advance();
        }
        
        const type = keywords.has(value) ? TokenType.KEYWORD : TokenType.IDENTIFIER;
        return new Token(type, value, this.line, startColumn);
    }

    readComment() {
        let value = '';
        let startColumn = this.column;
        
        // Skip '//'
        this.advance();
        this.advance();
        
        while (this.currentChar() && this.currentChar() !== '\n') {
            value += this.currentChar();
            this.advance();
        }
        
        return new Token(TokenType.COMMENT, value.trim(), this.line, startColumn);
    }

    tokenize() {
        this.tokens = [];
        
        while (this.currentChar()) {
            const ch = this.currentChar();
            
            if (/\s/.test(ch)) {
                if (ch === '\n') {
                    this.tokens.push(new Token(TokenType.NEWLINE, '\n', this.line, this.column));
                    this.advance();
                } else {
                    this.skipWhitespace();
                }
            } else if (/\d/.test(ch)) {
                this.tokens.push(this.readNumber());
            } else if (ch === '"') {
                this.tokens.push(this.readString());
            } else if (/[a-zA-Z_]/.test(ch)) {
                this.tokens.push(this.readIdentifier());
            } else if (ch === '/' && this.peek() === '/') {
                this.tokens.push(this.readComment());
            } else if (ch === '=' && this.peek() === '=') {
                this.tokens.push(new Token(TokenType.OPERATOR, '==', this.line, this.column));
                this.advance();
                this.advance();
            } else if (ch === '!' && this.peek() === '=') {
                this.tokens.push(new Token(TokenType.OPERATOR, '!=', this.line, this.column));
                this.advance();
                this.advance();
            } else if (ch === '<' && this.peek() === '=') {
                this.tokens.push(new Token(TokenType.OPERATOR, '<=', this.line, this.column));
                this.advance();
                this.advance();
            } else if (ch === '>' && this.peek() === '=') {
                this.tokens.push(new Token(TokenType.OPERATOR, '>=', this.line, this.column));
                this.advance();
                this.advance();
            } else if (ch === '&' && this.peek() === '&') {
                this.tokens.push(new Token(TokenType.OPERATOR, '&&', this.line, this.column));
                this.advance();
                this.advance();
            } else if (ch === '|' && this.peek() === '|') {
                this.tokens.push(new Token(TokenType.OPERATOR, '||', this.line, this.column));
                this.advance();
                this.advance();
            } else if (operators.has(ch)) {
                this.tokens.push(new Token(TokenType.OPERATOR, ch, this.line, this.column));
                this.advance();
            } else {
                const tokenMap = {
                    '(': TokenType.LEFT_PAREN,
                    ')': TokenType.RIGHT_PAREN,
                    '{': TokenType.LEFT_BRACE,
                    '}': TokenType.RIGHT_BRACE,
                    '[': TokenType.LEFT_BRACKET,
                    ']': TokenType.RIGHT_BRACKET,
                    ';': TokenType.SEMICOLON,
                    ',': TokenType.COMMA,
                    ':': TokenType.COLON
                };
                
                if (tokenMap[ch]) {
                    this.tokens.push(new Token(tokenMap[ch], ch, this.line, this.column));
                    this.advance();
                } else {
                    throw new Error(`Unexpected character '${ch}' at line ${this.line}, column ${this.column}`);
                }
            }
        }
        
        this.tokens.push(new Token(TokenType.EOF, null, this.line, this.column));
        return this.tokens;
    }
}

// AST Node classes
class ASTNode {
    constructor(type) {
        this.type = type;
    }
}

class Program extends ASTNode {
    constructor(statements) {
        super('Program');
        this.statements = statements;
    }
}

class Expression extends ASTNode {
    constructor(type) {
        super(type);
    }
}

class BinaryExpression extends Expression {
    constructor(left, operator, right) {
        super('BinaryExpression');
        this.left = left;
        this.operator = operator;
        this.right = right;
    }
}

class UnaryExpression extends Expression {
    constructor(operator, operand) {
        super('UnaryExpression');
        this.operator = operator;
        this.operand = operand;
    }
}

class LiteralExpression extends Expression {
    constructor(value) {
        super('LiteralExpression');
        this.value = value;
    }
}

class IdentifierExpression extends Expression {
    constructor(name) {
        super('IdentifierExpression');
        this.name = name;
    }
}

class ArrayExpression extends Expression {
    constructor(elements) {
        super('ArrayExpression');
        this.elements = elements;
    }
}

class FunctionCallExpression extends Expression {
    constructor(name, arguments) {
        super('FunctionCallExpression');
        this.name = name;
        this.arguments = arguments;
    }
}

class AssignmentStatement extends ASTNode {
    constructor(name, value) {
        super('AssignmentStatement');
        this.name = name;
        this.value = value;
    }
}

class VariableDeclaration extends ASTNode {
    constructor(kind, name, value) {
        super('VariableDeclaration');
        this.kind = kind; // 'let' or 'var'
        this.name = name;
        this.value = value;
    }
}

class FunctionDeclaration extends ASTNode {
    constructor(name, parameters, body) {
        super('FunctionDeclaration');
        this.name = name;
        this.parameters = parameters;
        this.body = body;
    }
}

class IfStatement extends ASTNode {
    constructor(condition, thenStatement, elseStatement = null) {
        super('IfStatement');
        this.condition = condition;
        this.thenStatement = thenStatement;
        this.elseStatement = elseStatement;
    }
}

class WhileStatement extends ASTNode {
    constructor(condition, body) {
        super('WhileStatement');
        this.condition = condition;
        this.body = body;
    }
}

class ForStatement extends ASTNode {
    constructor(variable, start, end, body) {
        super('ForStatement');
        this.variable = variable;
        this.start = start;
        this.end = end;
        this.body = body;
    }
}

class ReturnStatement extends ASTNode {
    constructor(value = null) {
        super('ReturnStatement');
        this.value = value;
    }
}

class BlockStatement extends ASTNode {
    constructor(statements) {
        super('BlockStatement');
        this.statements = statements;
    }
}

class ExpressionStatement extends ASTNode {
    constructor(expression) {
        super('ExpressionStatement');
        this.expression = expression;
    }
}

// Parser class
class Parser {
    constructor(tokens) {
        this.tokens = tokens.filter(t => t.type !== TokenType.COMMENT && t.type !== TokenType.NEWLINE);
        this.pos = 0;
    }

    currentToken() {
        return this.pos < this.tokens.length ? this.tokens[this.pos] : null;
    }

    peek(offset = 1) {
        const pos = this.pos + offset;
        return pos < this.tokens.length ? this.tokens[pos] : null;
    }

    advance() {
        if (this.pos < this.tokens.length) {
            this.pos++;
        }
    }

    expect(type, value = null) {
        const token = this.currentToken();
        if (!token || token.type !== type || (value && token.value !== value)) {
            throw new Error(`Expected ${type}${value ? ` '${value}'` : ''} but got ${token ? token.type + ' ' + token.value : 'EOF'}`);
        }
        this.advance();
        return token;
    }

    parse() {
        const statements = [];
        
        while (this.currentToken() && this.currentToken().type !== TokenType.EOF) {
            const stmt = this.parseStatement();
            if (stmt) {
                statements.push(stmt);
            }
        }
        
        return new Program(statements);
    }

    parseStatement() {
        const token = this.currentToken();
        if (!token) return null;
        
        switch (token.type) {
            case TokenType.KEYWORD:
                switch (token.value) {
                    case 'let':
                    case 'var':
                        return this.parseVariableDeclaration();
                    case 'function':
                        return this.parseFunctionDeclaration();
                    case 'if':
                        return this.parseIfStatement();
                    case 'while':
                        return this.parseWhileStatement();
                    case 'for':
                        return this.parseForStatement();
                    case 'return':
                        return this.parseReturnStatement();
                    default:
                        return this.parseExpressionStatement();
                }
            case TokenType.LEFT_BRACE:
                return this.parseBlockStatement();
            case TokenType.IDENTIFIER:
                // Check if it's an assignment
                if (this.peek() && this.peek().type === TokenType.OPERATOR && this.peek().value === '=') {
                    return this.parseAssignmentStatement();
                }
                return this.parseExpressionStatement();
            default:
                return this.parseExpressionStatement();
        }
    }

    parseVariableDeclaration() {
        const kind = this.expect(TokenType.KEYWORD).value;
        const name = this.expect(TokenType.IDENTIFIER).value;
        this.expect(TokenType.OPERATOR, '=');
        const value = this.parseExpression();
        this.consumeOptionalSemicolon();
        return new VariableDeclaration(kind, name, value);
    }

    parseAssignmentStatement() {
        const name = this.expect(TokenType.IDENTIFIER).value;
        this.expect(TokenType.OPERATOR, '=');
        const value = this.parseExpression();
        this.consumeOptionalSemicolon();
        return new AssignmentStatement(name, value);
    }

    parseFunctionDeclaration() {
        this.expect(TokenType.KEYWORD, 'function');
        const name = this.expect(TokenType.IDENTIFIER).value;
        this.expect(TokenType.LEFT_PAREN);
        
        const parameters = [];
        if (this.currentToken() && this.currentToken().type === TokenType.IDENTIFIER) {
            parameters.push(this.expect(TokenType.IDENTIFIER).value);
            while (this.currentToken() && this.currentToken().type === TokenType.COMMA) {
                this.advance();
                parameters.push(this.expect(TokenType.IDENTIFIER).value);
            }
        }
        
        this.expect(TokenType.RIGHT_PAREN);
        const body = this.parseBlockStatement();
        return new FunctionDeclaration(name, parameters, body);
    }

    parseIfStatement() {
        this.expect(TokenType.KEYWORD, 'if');
        this.expect(TokenType.LEFT_PAREN);
        const condition = this.parseExpression();
        this.expect(TokenType.RIGHT_PAREN);
        const thenStatement = this.parseStatement();
        
        let elseStatement = null;
        if (this.currentToken() && this.currentToken().type === TokenType.KEYWORD && this.currentToken().value === 'else') {
            this.advance();
            elseStatement = this.parseStatement();
        }
        
        return new IfStatement(condition, thenStatement, elseStatement);
    }

    parseWhileStatement() {
        this.expect(TokenType.KEYWORD, 'while');
        this.expect(TokenType.LEFT_PAREN);
        const condition = this.parseExpression();
        this.expect(TokenType.RIGHT_PAREN);
        const body = this.parseStatement();
        return new WhileStatement(condition, body);
    }

    parseForStatement() {
        this.expect(TokenType.KEYWORD, 'for');
        this.expect(TokenType.LEFT_PAREN);
        const variable = this.expect(TokenType.IDENTIFIER).value;
        this.expect(TokenType.OPERATOR, '=');
        const start = this.parseExpression();
        this.expect(TokenType.SEMICOLON);
        const end = this.parseExpression();
        this.expect(TokenType.RIGHT_PAREN);
        const body = this.parseStatement();
        return new ForStatement(variable, start, end, body);
    }

    parseReturnStatement() {
        this.expect(TokenType.KEYWORD, 'return');
        let value = null;
        if (this.currentToken() && this.currentToken().type !== TokenType.SEMICOLON && this.currentToken().type !== TokenType.EOF) {
            value = this.parseExpression();
        }
        this.consumeOptionalSemicolon();
        return new ReturnStatement(value);
    }

    parseBlockStatement() {
        this.expect(TokenType.LEFT_BRACE);
        const statements = [];
        
        while (this.currentToken() && this.currentToken().type !== TokenType.RIGHT_BRACE) {
            const stmt = this.parseStatement();
            if (stmt) {
                statements.push(stmt);
            }
        }
        
        this.expect(TokenType.RIGHT_BRACE);
        return new BlockStatement(statements);
    }

    parseExpressionStatement() {
        const expression = this.parseExpression();
        this.consumeOptionalSemicolon();
        return new ExpressionStatement(expression);
    }

    parseExpression() {
        return this.parseLogicalOrExpression();
    }

    parseLogicalOrExpression() {
        let left = this.parseLogicalAndExpression();
        
        while (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && this.currentToken().value === '||') {
            const operator = this.currentToken().value;
            this.advance();
            const right = this.parseLogicalAndExpression();
            left = new BinaryExpression(left, operator, right);
        }
        
        return left;
    }

    parseLogicalAndExpression() {
        let left = this.parseEqualityExpression();
        
        while (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && this.currentToken().value === '&&') {
            const operator = this.currentToken().value;
            this.advance();
            const right = this.parseEqualityExpression();
            left = new BinaryExpression(left, operator, right);
        }
        
        return left;
    }

    parseEqualityExpression() {
        let left = this.parseComparisonExpression();
        
        while (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && ['==', '!='].includes(this.currentToken().value)) {
            const operator = this.currentToken().value;
            this.advance();
            const right = this.parseComparisonExpression();
            left = new BinaryExpression(left, operator, right);
        }
        
        return left;
    }

    parseComparisonExpression() {
        let left = this.parseAddExpression();
        
        while (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && ['<', '>', '<=', '>='].includes(this.currentToken().value)) {
            const operator = this.currentToken().value;
            this.advance();
            const right = this.parseAddExpression();
            left = new BinaryExpression(left, operator, right);
        }
        
        return left;
    }

    parseAddExpression() {
        let left = this.parseMultExpression();
        
        while (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && ['+', '-'].includes(this.currentToken().value)) {
            const operator = this.currentToken().value;
            this.advance();
            const right = this.parseMultExpression();
            left = new BinaryExpression(left, operator, right);
        }
        
        return left;
    }

    parseMultExpression() {
        let left = this.parseUnaryExpression();
        
        while (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && ['*', '/'].includes(this.currentToken().value)) {
            const operator = this.currentToken().value;
            this.advance();
            const right = this.parseUnaryExpression();
            left = new BinaryExpression(left, operator, right);
        }
        
        return left;
    }

    parseUnaryExpression() {
        if (this.currentToken() && this.currentToken().type === TokenType.OPERATOR && ['!', '-'].includes(this.currentToken().value)) {
            const operator = this.currentToken().value;
            this.advance();
            const operand = this.parseUnaryExpression();
            return new UnaryExpression(operator, operand);
        }
        
        return this.parsePrimaryExpression();
    }

    parsePrimaryExpression() {
        const token = this.currentToken();
        if (!token) {
            throw new Error('Unexpected end of input');
        }
        
        switch (token.type) {
            case TokenType.NUMBER:
                this.advance();
                return new LiteralExpression(token.value);
            case TokenType.STRING:
                this.advance();
                return new LiteralExpression(token.value);
            case TokenType.KEYWORD:
                if (token.value === 'true') {
                    this.advance();
                    return new LiteralExpression(true);
                } else if (token.value === 'false') {
                    this.advance();
                    return new LiteralExpression(false);
                }
                throw new Error(`Unexpected keyword '${token.value}'`);
            case TokenType.IDENTIFIER:
                const name = token.value;
                this.advance();
                
                // Check if it's a function call
                if (this.currentToken() && this.currentToken().type === TokenType.LEFT_PAREN) {
                    this.advance();
                    const args = [];
                    
                    if (this.currentToken() && this.currentToken().type !== TokenType.RIGHT_PAREN) {
                        args.push(this.parseExpression());
                        while (this.currentToken() && this.currentToken().type === TokenType.COMMA) {
                            this.advance();
                            args.push(this.parseExpression());
                        }
                    }
                    
                    this.expect(TokenType.RIGHT_PAREN);
                    return new FunctionCallExpression(name, args);
                }
                
                return new IdentifierExpression(name);
            case TokenType.LEFT_BRACKET:
                return this.parseArrayExpression();
            case TokenType.LEFT_PAREN:
                this.advance();
                const expr = this.parseExpression();
                this.expect(TokenType.RIGHT_PAREN);
                return expr;
            default:
                throw new Error(`Unexpected token '${token.value}' of type ${token.type}`);
        }
    }

    parseArrayExpression() {
        this.expect(TokenType.LEFT_BRACKET);
        const elements = [];
        
        if (this.currentToken() && this.currentToken().type !== TokenType.RIGHT_BRACKET) {
            elements.push(this.parseExpression());
            while (this.currentToken() && this.currentToken().type === TokenType.COMMA) {
                this.advance();
                elements.push(this.parseExpression());
            }
        }
        
        this.expect(TokenType.RIGHT_BRACKET);
        return new ArrayExpression(elements);
    }

    consumeOptionalSemicolon() {
        if (this.currentToken() && this.currentToken().type === TokenType.SEMICOLON) {
            this.advance();
        }
    }
}

// Environment for variable scoping
class Environment {
    constructor(parent = null) {
        this.parent = parent;
        this.variables = new Map();
    }

    define(name, value) {
        this.variables.set(name, value);
    }

    get(name) {
        if (this.variables.has(name)) {
            return this.variables.get(name);
        }
        if (this.parent) {
            return this.parent.get(name);
        }
        throw new Error(`Undefined variable '${name}'`);
    }

    set(name, value) {
        if (this.variables.has(name)) {
            this.variables.set(name, value);
            return;
        }
        if (this.parent) {
            this.parent.set(name, value);
            return;
        }
        throw new Error(`Undefined variable '${name}'`);
    }
}

// Runtime values
class TeachFunction {
    constructor(name, parameters, body, closure) {
        this.name = name;
        this.parameters = parameters;
        this.body = body;
        this.closure = closure;
    }
}

class ReturnException extends Error {
    constructor(value) {
        super('Return');
        this.value = value;
    }
}

// Interpreter class
class Interpreter {
    constructor() {
        this.globalEnvironment = new Environment();
        this.environment = this.globalEnvironment;
        this.output = [];
        this.inputQueue = [];
        this.inputCallback = null;
        this.setupBuiltins();
    }

    setupBuiltins() {
        // I/O Functions
        this.globalEnvironment.define('print', (value) => {
            const output = value === undefined ? '' : this.valueToString(value);
            this.output.push(output);
            return undefined;
        });

        this.globalEnvironment.define('input', (prompt) => {
            if (prompt !== undefined) {
                this.output.push(this.valueToString(prompt));
            }
            
            return new Promise((resolve) => {
                this.inputCallback = resolve;
            });
        });

        // Math Functions
        this.globalEnvironment.define('abs', (n) => {
            if (typeof n !== 'number') throw new Error('abs() requires a number');
            return Math.abs(n);
        });

        this.globalEnvironment.define('min', (a, b) => {
            if (typeof a !== 'number' || typeof b !== 'number') throw new Error('min() requires two numbers');
            return Math.min(a, b);
        });

        this.globalEnvironment.define('max', (a, b) => {
            if (typeof a !== 'number' || typeof b !== 'number') throw new Error('max() requires two numbers');
            return Math.max(a, b);
        });

        this.globalEnvironment.define('sqrt', (n) => {
            if (typeof n !== 'number') throw new Error('sqrt() requires a number');
            if (n < 0) throw new Error('sqrt() requires a non-negative number');
            return Math.sqrt(n);
        });

        this.globalEnvironment.define('pow', (base, exponent) => {
            if (typeof base !== 'number' || typeof exponent !== 'number') throw new Error('pow() requires two numbers');
            return Math.pow(base, exponent);
        });

        // String Functions
        this.globalEnvironment.define('length', (str) => {
            if (typeof str !== 'string') throw new Error('length() requires a string');
            return str.length;
        });

        this.globalEnvironment.define('substring', (str, start, length) => {
            if (typeof str !== 'string' || typeof start !== 'number' || typeof length !== 'number') {
                throw new Error('substring() requires a string and two numbers');
            }
            return str.substr(start, length);
        });

        this.globalEnvironment.define('concat', (str1, str2) => {
            if (typeof str1 !== 'string' || typeof str2 !== 'string') {
                throw new Error('concat() requires two strings');
            }
            return str1 + str2;
        });

        // Type Conversion
        this.globalEnvironment.define('toString', (value) => {
            return this.valueToString(value);
        });

        this.globalEnvironment.define('toNumber', (str) => {
            if (typeof str !== 'string') throw new Error('toNumber() requires a string');
            const num = parseFloat(str);
            if (isNaN(num)) throw new Error(`Cannot convert '${str}' to number`);
            return num;
        });
    }

    valueToString(value) {
        if (value === null || value === undefined) return '';
        if (typeof value === 'boolean') return value ? 'true' : 'false';
        if (Array.isArray(value)) return '[' + value.map(v => this.valueToString(v)).join(', ') + ']';
        if (value instanceof TeachFunction) return `[Function: ${value.name}]`;
        return String(value);
    }

    async interpret(ast) {
        this.output = [];
        try {
            await this.evaluateProgram(ast);
        } catch (error) {
            if (!(error instanceof ReturnException)) {
                throw error;
            }
        }
        return this.output.join('\n');
    }

    async evaluateProgram(program) {
        for (const statement of program.statements) {
            await this.evaluateStatement(statement);
        }
    }

    async evaluateStatement(statement) {
        switch (statement.type) {
            case 'VariableDeclaration':
                const value = await this.evaluateExpression(statement.value);
                this.environment.define(statement.name, value);
                break;
            
            case 'AssignmentStatement':
                const assignValue = await this.evaluateExpression(statement.value);
                this.environment.set(statement.name, assignValue);
                break;
            
            case 'FunctionDeclaration':
                const func = new TeachFunction(statement.name, statement.parameters, statement.body, this.environment);
                this.environment.define(statement.name, func);
                break;
            
            case 'IfStatement':
                const condition = await this.evaluateExpression(statement.condition);
                if (this.isTruthy(condition)) {
                    await this.evaluateStatement(statement.thenStatement);
                } else if (statement.elseStatement) {
                    await this.evaluateStatement(statement.elseStatement);
                }
                break;
            
            case 'WhileStatement':
                while (this.isTruthy(await this.evaluateExpression(statement.condition))) {
                    await this.evaluateStatement(statement.body);
                }
                break;
            
            case 'ForStatement':
                const start = await this.evaluateExpression(statement.start);
                const end = await this.evaluateExpression(statement.end);
                if (typeof start !== 'number' || typeof end !== 'number') {
                    throw new Error('For loop bounds must be numbers');
                }
                
                const prevEnv = this.environment;
                this.environment = new Environment(this.environment);
                
                for (let i = start; i < end; i++) {
                    this.environment.define(statement.variable, i);
                    await this.evaluateStatement(statement.body);
                }
                
                this.environment = prevEnv;
                break;
            
            case 'ReturnStatement':
                const returnValue = statement.value ? await this.evaluateExpression(statement.value) : undefined;
                throw new ReturnException(returnValue);
            
            case 'BlockStatement':
                const prevBlockEnv = this.environment;
                this.environment = new Environment(this.environment);
                
                for (const stmt of statement.statements) {
                    await this.evaluateStatement(stmt);
                }
                
                this.environment = prevBlockEnv;
                break;
            
            case 'ExpressionStatement':
                await this.evaluateExpression(statement.expression);
                break;
            
            default:
                throw new Error(`Unknown statement type: ${statement.type}`);
        }
    }

    async evaluateExpression(expression) {
        switch (expression.type) {
            case 'LiteralExpression':
                return expression.value;
            
            case 'IdentifierExpression':
                return this.environment.get(expression.name);
            
            case 'ArrayExpression':
                const elements = [];
                for (const element of expression.elements) {
                    elements.push(await this.evaluateExpression(element));
                }
                return elements;
            
            case 'BinaryExpression':
                const left = await this.evaluateExpression(expression.left);
                const right = await this.evaluateExpression(expression.right);
                return this.evaluateBinaryOperation(left, expression.operator, right);
            
            case 'UnaryExpression':
                const operand = await this.evaluateExpression(expression.operand);
                return this.evaluateUnaryOperation(expression.operator, operand);
            
            case 'FunctionCallExpression':
                const func = this.environment.get(expression.name);
                const args = [];
                for (const arg of expression.arguments) {
                    args.push(await this.evaluateExpression(arg));
                }
                return await this.callFunction(func, args);
            
            default:
                throw new Error(`Unknown expression type: ${expression.type}`);
        }
    }

    evaluateBinaryOperation(left, operator, right) {
        switch (operator) {
            case '+':
                if (typeof left === 'string' || typeof right === 'string') {
                    return this.valueToString(left) + this.valueToString(right);
                }
                if (typeof left === 'number' && typeof right === 'number') {
                    return left + right;
                }
                throw new Error('Invalid operands for +');
            
            case '-':
                if (typeof left === 'number' && typeof right === 'number') {
                    return left - right;
                }
                throw new Error('Invalid operands for -');
            
            case '*':
                if (typeof left === 'number' && typeof right === 'number') {
                    return left * right;
                }
                throw new Error('Invalid operands for *');
            
            case '/':
                if (typeof left === 'number' && typeof right === 'number') {
                    if (right === 0) throw new Error('Division by zero');
                    return left / right;
                }
                throw new Error('Invalid operands for /');
            
            case '==':
                return left === right;
            
            case '!=':
                return left !== right;
            
            case '<':
                if (typeof left === 'number' && typeof right === 'number') {
                    return left < right;
                }
                throw new Error('Invalid operands for <');
            
            case '>':
                if (typeof left === 'number' && typeof right === 'number') {
                    return left > right;
                }
                throw new Error('Invalid operands for >');
            
            case '<=':
                if (typeof left === 'number' && typeof right === 'number') {
                    return left <= right;
                }
                throw new Error('Invalid operands for <=');
            
            case '>=':
                if (typeof left === 'number' && typeof right === 'number') {
                    return left >= right;
                }
                throw new Error('Invalid operands for >=');
            
            case '&&':
                return this.isTruthy(left) && this.isTruthy(right);
            
            case '||':
                return this.isTruthy(left) || this.isTruthy(right);
            
            default:
                throw new Error(`Unknown binary operator: ${operator}`);
        }
    }

    evaluateUnaryOperation(operator, operand) {
        switch (operator) {
            case '-':
                if (typeof operand === 'number') {
                    return -operand;
                }
                throw new Error('Invalid operand for unary -');
            
            case '!':
                return !this.isTruthy(operand);
            
            default:
                throw new Error(`Unknown unary operator: ${operator}`);
        }
    }

    async callFunction(func, args) {
        if (typeof func === 'function') {
            // Built-in function
            return await func(...args);
        } else if (func instanceof TeachFunction) {
            // User-defined function
            if (args.length !== func.parameters.length) {
                throw new Error(`Function ${func.name} expects ${func.parameters.length} arguments, got ${args.length}`);
            }
            
            const prevEnv = this.environment;
            this.environment = new Environment(func.closure);
            
            for (let i = 0; i < func.parameters.length; i++) {
                this.environment.define(func.parameters[i], args[i]);
            }
            
            try {
                await this.evaluateStatement(func.body);
                this.environment = prevEnv;
                return undefined;
            } catch (error) {
                this.environment = prevEnv;
                if (error instanceof ReturnException) {
                    return error.value;
                }
                throw error;
            }
        } else {
            throw new Error(`'${func}' is not a function`);
        }
    }

    isTruthy(value) {
        if (value === null || value === undefined) return false;
        if (typeof value === 'boolean') return value;
        if (typeof value === 'number') return value !== 0;
        if (typeof value === 'string') return value !== '';
        if (Array.isArray(value)) return value.length > 0;
        return true;
    }

    provideInput(input) {
        if (this.inputCallback) {
            this.inputCallback(input);
            this.inputCallback = null;
        }
    }
}

// Main execution function
async function executeTeachCode(code, inputCallback = null) {
    try {
        const lexer = new Lexer(code);
        const tokens = lexer.tokenize();
        
        const parser = new Parser(tokens);
        const ast = parser.parse();
        
        const interpreter = new Interpreter();
        if (inputCallback) {
            interpreter.inputCallback = inputCallback;
        }
        
        const output = await interpreter.interpret(ast);
        return { success: true, output, interpreter };
    } catch (error) {
        return { success: false, error: error.message };
    }
}

// Export for use in other modules
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { executeTeachCode, Interpreter, Lexer, Parser };
}