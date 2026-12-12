var compilePaintScript;
(function () {
  const modules = {
"lexer": function(module, exports, require) {
"use strict";
// lexer.ts
// Compile to a json ir that gets linked then interpreted by a vm
// This file compiles a single file at a time.
Object.defineProperty(exports, "__esModule", { value: true });
exports.lex = lex;
function isDigit(c) {
    return c >= "0" && c <= "9";
}
function isAlpha(c) {
    return ((c >= "a" && c <= "z") ||
        (c >= "A" && c <= "Z") ||
        c === "_");
}
function isWhitespace(c) {
    return c === " " ||
        c === "\t" ||
        c === "\n" ||
        c === "\r";
}
function isNewline(c) {
    return c === "\n";
}
function makeToken(token) {
    return token;
}
function lex(source) {
    var _a;
    const tokens = [];
    let i = 0;
    let line = 1;
    let column = 1;
    let terminated = true;
    while (i < source.length) {
        const c = source[i];
        // Skip whitespace
        if (c === "\n") {
            line++;
            column = 1;
            i++;
            continue;
        }
        if (c === " " || c === "\t" || c === "\r") {
            i++;
            column++;
            continue;
        }
        // Single line comments
        if (c === "/" &&
            source[i + 1] === "/") {
            while (i < source.length &&
                source[i] !== "\n") {
                i++;
                column++;
            }
            continue;
        }
        // Multi-line comments
        if (c === "/" &&
            source[i + 1] === "*") {
            i += 2;
            column += 2;
            while (i < source.length &&
                !(source[i] === "*" && source[i + 1] === "/")) {
                if (source[i] === "\n") {
                    line++;
                    column = 1;
                }
                else {
                    column++;
                }
                i++;
            }
            if (i >= source.length) {
                throw new Error("Unterminated multi-line comment");
            }
            i += 2;
            column += 2;
            continue;
        }
        const operator = [
            "==", "!=", "<=", ">=", "&&", "||",
            "++", "--", "+=", "-=", "*=", "/=",
            "!", "+", "-", "*", "/", "=", "<", ">"
        ].find(value => source.startsWith(value, i));
        if (operator) {
            tokens.push({
                type: "OP",
                value: operator,
                line,
                column,
                position: i
            });
            i += operator.length;
            column += operator.length;
            continue;
        }
        // PaintScript options like version and current sprite.
        if (c === "#") {
            const startLine = line;
            const startColumn = column;
            const startPosition = i;
            i++;
            column++;
            // Key
            let value = "";
            while (i < source.length &&
                !isWhitespace(source[i])) {
                value += source[i];
                i++;
                column++;
            }
            tokens.push({
                type: "OPTION",
                value,
                line: startLine,
                column: startColumn,
                position: startPosition
            });
            // Value
            value = "";
            // Skip empty space
            while (i < source.length &&
                (source[i] === " " || source[i] === "\t")) {
                i++;
                column++;
            }
            const startLine2 = line;
            const startColumn2 = column;
            const startPosition2 = i;
            while (i < source.length &&
                !isNewline(source[i])) {
                value += source[i];
                i++;
                column++;
            }
            tokens.push({
                type: "IDENT",
                value,
                line: startLine2,
                column: startColumn2,
                position: startPosition2
            });
            continue;
        }
        // Event names
        if (c === "@") {
            const startLine = line;
            const startColumn = column;
            const startPosition = i;
            i++;
            column++;
            let name = "";
            while (i < source.length &&
                (isAlpha(source[i]) || isDigit(source[i]))) {
                name += source[i];
                i++;
                column++;
            }
            tokens.push({
                type: "EVENT",
                value: name,
                line: startLine,
                column: startColumn,
                position: startPosition
            });
            continue;
        }
        // Strings
        if (c === '"' || c === "'") {
            const startLine = line;
            const startColumn = column;
            const startPosition = i;
            terminated = false;
            const quote = c;
            i++;
            column++;
            let value = "";
            while (i < source.length) {
                const current = source[i];
                if (current === "\\") {
                    i++;
                    column++;
                    if (i >= source.length)
                        throw new Error(`Invalid escape sequence at line ${line}, column ${column}`);
                    value += source[i];
                    i++;
                    column++;
                    continue;
                }
                if (current === quote) {
                    terminated = true;
                    i++;
                    column++;
                    break;
                }
                if (current === "\n") {
                    line++;
                    column = 1;
                }
                else {
                    column++;
                }
                value += current;
                i++;
            }
            tokens.push({
                type: "STRING",
                value,
                line: startLine,
                column: startColumn,
                position: startPosition
            });
            continue;
        }
        // Numbers
        if (isDigit(c)) {
            const startLine = line;
            const startColumn = column;
            const startPosition = i;
            let value = "";
            while (i < source.length && isDigit(source[i])) {
                value += source[i];
                i++;
                column++;
            }
            if (source[i] === "." && isDigit((_a = source[i + 1]) !== null && _a !== void 0 ? _a : "")) {
                value += source[i];
                i++;
                column++;
                while (i < source.length && isDigit(source[i])) {
                    value += source[i];
                    i++;
                    column++;
                }
            }
            tokens.push({
                type: "NUMBER",
                value: parseFloat(value),
                line: startLine,
                column: startColumn,
                position: startPosition
            });
            continue;
        }
        // Identifiers
        if (isAlpha(c)) {
            const startLine = line;
            const startColumn = column;
            const startPosition = i;
            let value = "";
            while (i < source.length &&
                (isAlpha(source[i]) || isDigit(source[i]))) {
                value += source[i];
                i++;
                column++;
            }
            // Parse keywords
            switch (value) {
                case "var":
                    tokens.push({
                        type: "VAR",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "const":
                    tokens.push({
                        type: "CONST",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "function":
                    tokens.push({
                        type: "FUNCTION",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "return":
                    tokens.push({
                        type: "RETURN",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "class":
                    tokens.push({
                        type: "CLASSDEF",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "empty":
                    tokens.push({
                        type: "empty",
                        value: null,
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                // Modifiers
                case "public":
                    tokens.push({
                        type: "MODIFIER",
                        value: "public",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "private":
                    tokens.push({
                        type: "MODIFIER",
                        value: "private",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "global":
                    tokens.push({
                        type: "MODIFIER",
                        value: "global",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                case "strict":
                    tokens.push({
                        type: "MODIFIER",
                        value: "strict",
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
                    break;
                // Identifier
                default:
                    tokens.push({
                        type: "IDENT",
                        value,
                        line: startLine,
                        column: startColumn,
                        position: startPosition
                    });
            }
            continue;
        }
        // Single-character symbols
        switch (c) {
            case "(":
                tokens.push({
                    type: "LPAREN",
                    value: "(",
                    line,
                    column,
                    position: i
                });
                break;
            case ")":
                tokens.push({
                    type: "RPAREN",
                    value: ")",
                    line,
                    column,
                    position: i
                });
                break;
            case "{":
                tokens.push({
                    type: "LBRACE",
                    value: "{",
                    line,
                    column,
                    position: i
                });
                break;
            case "}":
                tokens.push({
                    type: "RBRACE",
                    value: "}",
                    line,
                    column,
                    position: i
                });
                break;
            case "[":
                tokens.push({
                    type: "LBRACKET",
                    value: "[",
                    line,
                    column,
                    position: i
                });
                break;
            case "]":
                tokens.push({
                    type: "RBRACKET",
                    value: "]",
                    line,
                    column,
                    position: i
                });
                break;
            case ":":
                tokens.push({
                    type: "COLON",
                    value: ":",
                    line,
                    column,
                    position: i
                });
                break;
            case ";":
                tokens.push({
                    type: "SEMICOLON",
                    value: ";",
                    line,
                    column,
                    position: i
                });
                break;
            case ",":
                tokens.push({
                    type: "COMMA",
                    value: ",",
                    line,
                    column,
                    position: i
                });
                break;
            case ".":
                tokens.push({
                    type: "DOT",
                    value: ".",
                    line,
                    column,
                    position: i
                });
                break;
            default:
                throw new Error(`Unexpected character '${c}' at line ${line}, column ${column}`);
        }
        i++;
        column++;
    }
    if (!terminated) {
        throw new Error(`Unterminated string literal`);
    }
    tokens.push({
        type: "EOF",
        line,
        column,
        position: i
    });
    return tokens;
}

},
"parser": function(module, exports, require) {
"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.parse = parse;
function parse(tokens) {
    let i = 0;
    function current() {
        var _a;
        return (_a = tokens[i]) !== null && _a !== void 0 ? _a : tokens[tokens.length - 1];
    }
    function advance() {
        const token = current();
        if (token.type !== "EOF")
            i++;
        return token;
    }
    function expect(type) {
        const token = current();
        if (token.type !== type) {
            throw new Error(`Expected ${type}, got ${token.type} at line ${token.line}, column ${token.column}`);
        }
        advance();
        return token;
    }
    function matchType(...types) {
        if (!types.includes(current().type))
            return undefined;
        return advance();
    }
    function matchValue(...values) {
        const token = current();
        if (!("value" in token) || typeof token.value !== "string" || !values.includes(token.value))
            return undefined;
        return advance();
    }
    function isValue(value) {
        const token = current();
        return "value" in token && token.value === value;
    }
    function fail(message) {
        const token = current();
        throw new Error(`${message} at line ${token.line}, column ${token.column}`);
    }
    const options = [];
    while (current().type === "OPTION") {
        const key = expect("OPTION");
        const value = expect("IDENT");
        options.push({ name: key.value, value: value.value.trim() });
    }
    const declarations = [];
    while (current().type !== "EOF") {
        if (current().type === "EVENT") {
            declarations.push(parseEvent());
            continue;
        }
        const modifiers = parseModifiers();
        if (current().type === "FUNCTION") {
            declarations.push(parseFunction(modifiers));
        }
        else if (current().type === "VAR" || current().type === "CONST") {
            declarations.push(parseVariable(modifiers));
        }
        else {
            fail("Expected an event, function, or variable declaration");
        }
    }
    return {
        type: "Program",
        options,
        declarations
    };
    function parseModifiers() {
        const modifiers = [];
        while (current().type === "MODIFIER") {
            const modifier = advance();
            if ("value" in modifier && typeof modifier.value === "string") {
                modifiers.push(modifier.value);
            }
        }
        return modifiers;
    }
    function parseEvent() {
        var _a;
        const event = expect("EVENT");
        const name = canonicalEventName(event.value);
        if (!name)
            fail(`Not a valid event '${event.value}'`);
        const params = [];
        const filters = [];
        if (matchType("LPAREN")) {
            const hasTypedParams = current().type === "IDENT" &&
                ((_a = tokens[i + 1]) === null || _a === void 0 ? void 0 : _a.type) === "COLON";
            if (hasTypedParams) {
                while (current().type !== "RPAREN" && current().type !== "EOF") {
                    params.push(parseParameter(false));
                    if (!matchType("COMMA"))
                        break;
                }
            }
            else {
                while (current().type !== "RPAREN" && current().type !== "EOF") {
                    filters.push(parseExpression());
                    if (!matchType("COMMA"))
                        break;
                }
            }
            expect("RPAREN");
        }
        else {
            while (current().type === "IDENT") {
                filters.push(parsePostfix());
                if (!matchType("COMMA"))
                    break;
            }
        }
        if (params.length > 0 && filters.length > 0) {
            fail("An event cannot have both parameters and filters");
        }
        if (params.length > 0 && !eventAllowsParams(name)) {
            fail(`Event '${name}' does not support parameters`);
        }
        if (filters.length > 0 && !eventAllowsFilters(name)) {
            fail(`Event '${name}' does not support filters`);
        }
        const body = parseBlock();
        return {
            type: "EventHandler",
            name,
            params,
            filters,
            body
        };
    }
    function canonicalEventName(name) {
        const names = {
            start: "Start",
            receive: "receive",
            onclick: "OnClick",
            click: "OnClick",
            keydown: "KeyDown",
            keyup: "KeyUp",
            mousedown: "MouseDown",
            mouseup: "MouseUp",
            mouseover: "MouseOver",
            mouseout: "MouseOut",
            whensoundplay: "WhenSoundPlay",
            whensoundstop: "WhenSoundStop",
            whennetrequestsent: "WhenNetRequestSent",
            whennetrequestrespond: "WhenNetRequestRespond",
            refresh: "Refresh"
        };
        return names[name.toLowerCase()];
    }
    function eventAllowsParams(name) {
        return ["KeyDown", "KeyUp", "MouseDown", "MouseUp", "MouseOver", "MouseOut"].includes(name);
    }
    function eventAllowsFilters(name) {
        return ["receive", "KeyDown", "KeyUp", "MouseOver", "MouseOut", "WhenSoundPlay", "WhenSoundStop"].includes(name);
    }
    function parseFunction(modifiers = []) {
        expect("FUNCTION");
        const name = expect("IDENT").value;
        const params = parseParameters();
        const returnType = parseOptionalReturnType();
        const body = parseBlock();
        matchType("SEMICOLON");
        return {
            type: "FunctionDeclaration",
            name,
            returnType,
            modifiers,
            params,
            body
        };
    }
    function parseFunctionLiteral(modifiers = []) {
        expect("FUNCTION");
        const params = parseParameters();
        const returnType = parseOptionalReturnType();
        const body = parseBlock();
        return { type: "FunctionLiteral", returnType, modifiers, params, body };
    }
    function parseParameters() {
        expect("LPAREN");
        const params = [];
        while (current().type !== "RPAREN" && current().type !== "EOF") {
            params.push(parseParameter());
            if (!matchType("COMMA"))
                break;
        }
        expect("RPAREN");
        return params;
    }
    function parseParameter(canAssign = true) {
        const name = expect("IDENT").value;
        let paramType = "*";
        let defaultValue;
        if (matchType("COLON"))
            paramType = parseType();
        if (consumeOperator("=")) {
            if (!canAssign)
                fail("Event parameters cannot have default values");
            defaultValue = parseExpression();
        }
        return { name, paramType, defaultValue };
    }
    function parseOptionalReturnType() {
        if (!matchType("COLON"))
            return "*";
        return parseType();
    }
    function parseType() {
        if (consumeOperator("*"))
            return "*";
        return expect("IDENT").value;
    }
    function parseVariable(modifiers = [], requireTerminator = true) {
        const declaration = advance();
        if (declaration.type === "CONST")
            modifiers = [...modifiers, "const"];
        const name = expect("IDENT").value;
        let varType = "*";
        if (matchType("COLON"))
            varType = parseType();
        let value = { type: "empty", value: null };
        if (consumeOperator("="))
            value = parseExpression();
        else if (declaration.type === "CONST")
            fail("A const declaration requires an initial value");
        if (requireTerminator)
            consumeTerminator();
        return { type: "VariableDeclaration", name, varType, value, modifiers };
    }
    function parseBlock() {
        expect("LBRACE");
        const body = [];
        while (current().type !== "RBRACE" && current().type !== "EOF") {
            const statement = parseStatement();
            body.push(statement);
            if (statement.type === "RepeatStatement" &&
                statement.mode === "forever" &&
                current().type !== "RBRACE") {
                fail("'forever' must be the final instruction in its scope");
            }
        }
        expect("RBRACE");
        return body;
    }
    function parseBody() {
        if (matchValue("then")) {
            return current().type === "LBRACE" ? parseBlock() : [parseStatement()];
        }
        return current().type === "LBRACE" ? parseBlock() : [parseStatement()];
    }
    function parseStatement() {
        const token = current();
        if (token.type === "VAR" || token.type === "CONST")
            return parseVariable();
        if (token.type === "FUNCTION")
            return parseFunction();
        if (token.type === "MODIFIER") {
            const modifiers = parseModifiers();
            if (current().type === "FUNCTION")
                return parseFunction(modifiers);
            fail("Modifiers can only be used on declarations");
        }
        if (token.type === "RETURN")
            return parseReturn();
        if (token.type === "IDENT") {
            if (isValue("if"))
                return parseIf();
            if (isValue("repeat"))
                return parseRepeat();
            if (isValue("forever"))
                return parseForever();
            if (isValue("while"))
                return parseWhile();
            if (isValue("for"))
                return parseFor();
            if (isValue("wait"))
                return parseWait();
            if (isValue("Broadcast"))
                return parseBroadcast(false);
            if (isValue("BroadcastAndWait"))
                return parseBroadcast(true);
        }
        return parseExpressionStatement();
    }
    function parseIf() {
        advance();
        const negate = !!matchValue("not");
        expect("LPAREN");
        let condition = parseExpression();
        expect("RPAREN");
        if (negate)
            condition = { type: "UnaryExpression", operator: "!", expression: condition, prefix: true };
        const then = parseBody();
        const elseIf = [];
        let elseBody;
        while (matchValue("else")) {
            if (isValue("if")) {
                const nested = parseIf();
                elseIf.push({ condition: nested.condition, body: nested.then }, ...nested.elseIf);
                elseBody = nested.else;
                if (elseBody)
                    break;
            }
            else {
                elseBody = parseBody();
                break;
            }
        }
        return { type: "IfStatement", condition, then, elseIf, else: elseBody };
    }
    function parseRepeat() {
        advance();
        let mode = "times";
        let value;
        let condition;
        if (matchValue("until")) {
            mode = "until";
            expect("LPAREN");
            condition = parseExpression();
            expect("RPAREN");
        }
        else if (matchValue("while")) {
            mode = "while";
            expect("LPAREN");
            condition = parseExpression();
            expect("RPAREN");
        }
        else if (matchType("LPAREN")) {
            value = parseExpression();
            expect("RPAREN");
        }
        else {
            fail("Expected repeat count or 'until' condition");
        }
        return { type: "RepeatStatement", mode, value, condition, body: parseBlock() };
    }
    function parseForever() {
        advance();
        return { type: "RepeatStatement", mode: "forever", body: parseBlock() };
    }
    function parseWhile() {
        advance();
        expect("LPAREN");
        const condition = parseExpression();
        expect("RPAREN");
        return { type: "RepeatStatement", mode: "while", condition, body: parseBlock() };
    }
    function parseFor() {
        advance();
        expect("LPAREN");
        let initialization = null;
        if (current().type === "VAR" || current().type === "CONST") {
            initialization = parseVariable([], false);
        }
        else if (current().type !== "SEMICOLON") {
            initialization = parseExpression();
        }
        expect("SEMICOLON");
        const condition = current().type === "SEMICOLON" ? null : parseExpression();
        expect("SEMICOLON");
        const update = current().type === "RPAREN" ? null : parseExpression();
        expect("RPAREN");
        return { type: "ForStatement", initialization, condition, update, body: parseBlock() };
    }
    function parseWait() {
        advance();
        if (matchValue("until")) {
            expect("LPAREN");
            const condition = parseExpression();
            expect("RPAREN");
            consumeTerminator();
            return { type: "WaitStatement", mode: "until", condition };
        }
        let duration;
        let unit;
        if (matchType("LPAREN")) {
            if (current().type !== "RPAREN") {
                duration = parseExpression();
                if (matchType("COMMA"))
                    unit = parseExpression();
            }
            expect("RPAREN");
        }
        consumeTerminator();
        return { type: "WaitStatement", mode: "duration", duration, unit };
    }
    function parseBroadcast(wait) {
        advance();
        const message = expect("IDENT").value;
        consumeTerminator();
        return { type: "BroadcastStatement", message, wait };
    }
    function parseReturn() {
        advance();
        let value;
        if (current().type !== "SEMICOLON" &&
            current().type !== "RBRACE" &&
            current().type !== "EOF" &&
            current().line === tokens[i - 1].line) {
            value = parseExpression();
        }
        consumeTerminator();
        return { type: "ReturnStatement", value };
    }
    function parseExpressionStatement() {
        const expression = parseExpression();
        consumeTerminator();
        return { type: "ExpressionStatement", expression };
    }
    function consumeTerminator() {
        if (matchType("SEMICOLON"))
            return;
        if (current().type === "RBRACE" || current().type === "EOF")
            return;
        if (current().line > tokens[i - 1].line)
            return;
        fail("Expected ';' or a line break");
    }
    function parseExpression() {
        return parseAssignment();
    }
    function parseAssignment() {
        const target = parseLogicalOr();
        const operator = consumeOperator("=", "+=", "-=", "*=", "/=");
        if (operator) {
            const value = parseAssignment();
            return { type: "AssignmentExpression", target, operator, value };
        }
        return target;
    }
    function parseLogicalOr() {
        let expression = parseLogicalAnd();
        while (consumeOperator("||")) {
            expression = binary("||", expression, parseLogicalAnd());
        }
        return expression;
    }
    function parseLogicalAnd() {
        let expression = parseEquality();
        while (consumeOperator("&&")) {
            expression = binary("&&", expression, parseEquality());
        }
        return expression;
    }
    function parseEquality() {
        let expression = parseRelational();
        while (true) {
            const operator = consumeOperator("==", "!=");
            if (!operator)
                break;
            expression = binary(operator, expression, parseRelational());
        }
        return expression;
    }
    function parseRelational() {
        let expression = parseAddition();
        while (true) {
            const operator = consumeOperator("<", ">", "<=", ">=");
            if (!operator)
                break;
            expression = binary(operator, expression, parseAddition());
        }
        if (isValue("is")) {
            advance();
            const negate = !!matchValue("not");
            const typeName = expect("IDENT").value;
            let bindingName;
            if (current().type === "IDENT") {
                bindingName = expect("IDENT").value;
            }
            const test = {
                type: "TypeTestExpression",
                expression,
                typeName,
                bindingName
            };
            return negate
                ? { type: "UnaryExpression", operator: "!", expression: test, prefix: true }
                : test;
        }
        return expression;
    }
    function parseAddition() {
        let expression = parseMultiplication();
        while (true) {
            const operator = consumeOperator("+", "-");
            if (!operator)
                break;
            expression = binary(operator, expression, parseMultiplication());
        }
        return expression;
    }
    function parseMultiplication() {
        let expression = parseUnary();
        while (true) {
            const operator = consumeOperator("*", "/");
            if (!operator)
                break;
            expression = binary(operator, expression, parseUnary());
        }
        return expression;
    }
    function parseUnary() {
        const operator = consumeOperator("!", "-", "+");
        if (operator) {
            return { type: "UnaryExpression", operator, expression: parseUnary(), prefix: true };
        }
        if (matchValue("not")) {
            return { type: "UnaryExpression", operator: "!", expression: parseUnary(), prefix: true };
        }
        return parsePostfix();
    }
    function parsePostfix() {
        let expression = parsePrimary();
        while (true) {
            if (matchType("DOT")) {
                expression = {
                    type: "MemberExpression",
                    target: expression,
                    name: expect("IDENT").value
                };
                continue;
            }
            if (matchType("LBRACKET")) {
                const index = parseExpression();
                expect("RBRACKET");
                expression = { type: "IndexExpression", target: expression, index };
                continue;
            }
            if (matchType("LPAREN")) {
                const args = [];
                while (current().type !== "RPAREN" && current().type !== "EOF") {
                    args.push(parseExpression());
                    if (!matchType("COMMA"))
                        break;
                }
                expect("RPAREN");
                if (expression.type === "Identifier") {
                    expression = { type: "CallExpression", name: expression.name, args };
                }
                else if (expression.type === "MemberExpression") {
                    expression = {
                        type: "MemberCallExpression",
                        target: expression.target,
                        name: expression.name,
                        args
                    };
                }
                else {
                    fail("Only named functions and members can be called");
                }
                continue;
            }
            const operator = consumeOperator("++", "--");
            if (operator) {
                expression = {
                    type: "UnaryExpression",
                    operator,
                    expression,
                    prefix: false
                };
                continue;
            }
            break;
        }
        return expression;
    }
    function parsePrimary() {
        const token = current();
        if (token.type === "NUMBER") {
            advance();
            return { type: "NumberLiteral", value: token.value };
        }
        if (token.type === "STRING") {
            advance();
            return { type: "StringLiteral", value: token.value };
        }
        if (token.type === "empty") {
            advance();
            return { type: "empty", value: null };
        }
        if (token.type === "LPAREN") {
            advance();
            const expression = parseExpression();
            expect("RPAREN");
            return expression;
        }
        if (token.type === "LBRACE")
            return parseObjectLiteral();
        if (token.type === "FUNCTION")
            return parseFunctionLiteral();
        if (token.type === "MODIFIER") {
            const modifiers = parseModifiers();
            if (current().type === "FUNCTION")
                return parseFunctionLiteral(modifiers);
            fail("A modifier here must precede a function literal");
        }
        if (token.type === "IDENT") {
            advance();
            if (token.value === "call") {
                const event = expect("EVENT");
                const name = canonicalEventName(event.value);
                if (!name)
                    fail(`Not a valid event '${event.value}'`);
                const args = parseOptionalCallArguments();
                return {
                    type: "EventCallExpression",
                    name: name === "Refresh" ? "refresh" : name,
                    args
                };
            }
            if (token.value === "true" || token.value === "false") {
                return { type: "BooleanLiteral", value: token.value === "true" };
            }
            if (token.value === "null")
                return { type: "empty", value: null };
            return { type: "Identifier", name: token.value };
        }
        fail(`Unexpected token ${token.type}`);
    }
    function parseOptionalCallArguments() {
        if (!matchType("LPAREN"))
            return [];
        const args = [];
        while (current().type !== "RPAREN" && current().type !== "EOF") {
            args.push(parseExpression());
            if (!matchType("COMMA"))
                break;
        }
        expect("RPAREN");
        return args;
    }
    function parseObjectLiteral() {
        expect("LBRACE");
        const properties = [];
        while (current().type !== "RBRACE" && current().type !== "EOF") {
            const key = current().type === "STRING"
                ? advance().value
                : expect("IDENT").value;
            expect("COLON");
            properties.push({ name: key, value: parseExpression() });
            if (!matchType("COMMA"))
                break;
        }
        expect("RBRACE");
        return { type: "ObjectLiteral", properties };
    }
    function consumeOperator(...operators) {
        const token = current();
        if (token.type !== "OP" || !operators.includes(token.value))
            return undefined;
        advance();
        return token.value;
    }
    function binary(operator, left, right) {
        return { type: "BinaryExpression", operator, left, right };
    }
}

},
"tokens": function(module, exports, require) {
"use strict";
// tokens.ts
Object.defineProperty(exports, "__esModule", { value: true });

},
"compiler": function(module, exports, require) {
"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.compilePaintScript = compilePaintScript;
const lexer_1 = require("./lexer");
const parser_1 = require("./parser");
function literal(type, value) {
    return { kind: "literal", type, value };
}
function staticValue(expression) {
    switch (expression.type) {
        case "NumberLiteral":
        case "StringLiteral":
        case "BooleanLiteral":
            return expression.value;
        case "empty":
            return null;
        case "ObjectLiteral": {
            const value = {};
            for (const property of expression.properties) {
                value[property.name] = staticValue(property.value);
            }
            return value;
        }
        default:
            return null;
    }
}
function memberName(instanceName, method) {
    return {
        kind: "member",
        args: [literal("String", instanceName), literal("String", method)]
    };
}
function expressionToIR(expression, instanceName) {
    switch (expression.type) {
        case "NumberLiteral":
            return literal("Number", expression.value);
        case "StringLiteral":
            return literal("String", expression.value);
        case "BooleanLiteral":
            return literal("Boolean", expression.value);
        case "empty":
            return literal("*", null);
        case "Identifier":
            return expression.name === "this"
                ? { kind: "this" }
                : { kind: "var", name: expression.name };
        case "BinaryExpression":
            return {
                kind: "binary",
                op: expression.operator,
                left: expressionToIR(expression.left, instanceName),
                right: expressionToIR(expression.right, instanceName)
            };
        case "UnaryExpression":
            return {
                kind: "unary",
                op: expression.operator,
                expr: expressionToIR(expression.expression, instanceName),
                prefix: expression.prefix
            };
        case "TypeTestExpression":
            return {
                kind: "expression",
                op: "is",
                args: [
                    expressionToIR(expression.expression, instanceName),
                    { kind: "type", value: expression.typeName }
                ]
            };
        case "AssignmentExpression":
            return {
                kind: "assignment",
                op: expression.operator,
                target: expressionToIR(expression.target, instanceName),
                value: expressionToIR(expression.value, instanceName)
            };
        case "EventCallExpression":
            return {
                kind: "event_call",
                name: expression.name,
                args: expression.args.map(argument => expressionToIR(argument, instanceName))
            };
        case "CallExpression":
            return {
                kind: "call",
                name: expression.name,
                args: expression.args.map(argument => expressionToIR(argument, instanceName))
            };
        case "MemberExpression":
            return {
                kind: "property",
                target: expressionToIR(expression.target, instanceName),
                name: expression.name
            };
        case "IndexExpression":
            return {
                kind: "index",
                target: expressionToIR(expression.target, instanceName),
                index: expressionToIR(expression.index, instanceName)
            };
        case "MemberCallExpression":
            return {
                kind: "member",
                target: expression.target.type === "Identifier" && expression.target.name === "this"
                    ? instanceName
                    : expressionToIR(expression.target, instanceName),
                method: expression.name,
                args: expression.args.map(argument => expressionToIR(argument, instanceName))
            };
        case "ObjectLiteral": {
            const properties = {};
            for (const property of expression.properties) {
                properties[property.name] = expressionToIR(property.value, instanceName);
            }
            return { kind: "object", properties };
        }
        case "FunctionLiteral":
            return {
                kind: "function",
                parameters: expression.params.map(parameter => ({
                    name: parameter.name,
                    type: parameter.paramType
                })),
                returnType: expression.returnType,
                code: expression.body.map(statement => statementToIR(statement, instanceName, new Set()))
            };
    }
}
function toCallInstruction(name, args, instanceName) {
    return {
        op: "call",
        fields: {
            name,
            args: args.map(argument => expressionToIR(argument, instanceName))
        }
    };
}
function variableMetadata(variable) {
    return {
        name: variable.name,
        type: variable.varType,
        value: {
            type: variable.varType,
            value: staticValue(variable.value)
        },
        isPublic: variable.modifiers.includes("public"),
        isPrivate: variable.modifiers.includes("private"),
        isConst: variable.modifiers.includes("const")
    };
}
function assignmentTarget(expression, instanceName) {
    if (expression.type === "Identifier")
        return expression.name;
    if (expression.type === "MemberExpression") {
        const target = expression.target.type === "Identifier" && expression.target.name === "this"
            ? instanceName
            : expression.target.type === "Identifier"
                ? expression.target.name
                : null;
        if (target !== null)
            return { target, method: expression.name };
    }
    return expressionToIR(expression, instanceName);
}
function typeBinding(statement, instanceName) {
    if (statement.type !== "IfStatement" ||
        statement.condition.type !== "TypeTestExpression" ||
        !statement.condition.bindingName) {
        return [];
    }
    return [{
            op: "var",
            fields: {
                name: statement.condition.bindingName,
                type: statement.condition.typeName,
                value: {
                    kind: "cast",
                    type: statement.condition.typeName,
                    value: expressionToIR(statement.condition.expression, instanceName)
                }
            }
        }];
}
function statementToIR(statement, instanceName, functionNames) {
    var _a;
    switch (statement.type) {
        case "VariableDeclaration":
            return {
                op: "var",
                fields: {
                    name: statement.name,
                    type: statement.varType,
                    value: expressionToIR(statement.value, instanceName),
                    isConst: statement.modifiers.includes("const")
                }
            };
        case "FunctionDeclaration":
            return {
                op: "function",
                fields: functionMetadata(statement, instanceName, functionNames)
            };
        case "IfStatement":
            {
                let otherwise = ((_a = statement.else) !== null && _a !== void 0 ? _a : []).map(child => statementToIR(child, instanceName, functionNames));
                for (let i = statement.elseIf.length - 1; i >= 0; i--) {
                    const branch = statement.elseIf[i];
                    otherwise = [{
                            op: "if",
                            fields: {
                                condition: expressionToIR(branch.condition, instanceName),
                                then: branch.body.map(child => statementToIR(child, instanceName, functionNames)),
                                else: otherwise
                            }
                        }];
                }
                return {
                    op: "if",
                    fields: {
                        condition: expressionToIR(statement.condition, instanceName),
                        then: [
                            ...typeBinding(statement, instanceName),
                            ...statement.then.map(child => statementToIR(child, instanceName, functionNames))
                        ],
                        else: otherwise
                    }
                };
            }
        case "RepeatStatement":
            return {
                op: "repeat",
                fields: {
                    mode: statement.mode,
                    condition: statement.mode === "times"
                        ? statement.value
                            ? expressionToIR(statement.value, instanceName)
                            : null
                        : statement.condition
                            ? expressionToIR(statement.condition, instanceName)
                            : null,
                    body: statement.body.map(child => statementToIR(child, instanceName, functionNames))
                }
            };
        case "ForStatement":
            return {
                op: "for",
                fields: {
                    initialization: statement.initialization === null
                        ? null
                        : statement.initialization.type === "VariableDeclaration"
                            ? statementToIR(statement.initialization, instanceName, functionNames)
                            : expressionToIR(statement.initialization, instanceName),
                    condition: statement.condition
                        ? expressionToIR(statement.condition, instanceName)
                        : null,
                    update: statement.update
                        ? expressionToIR(statement.update, instanceName)
                        : null,
                    body: statement.body.map(child => statementToIR(child, instanceName, functionNames))
                }
            };
        case "WaitStatement":
            return statement.mode === "until"
                ? {
                    op: "wait_until",
                    fields: { condition: expressionToIR(statement.condition, instanceName) }
                }
                : {
                    op: "wait",
                    fields: {
                        duration: statement.duration
                            ? expressionToIR(statement.duration, instanceName)
                            : null,
                        unit: statement.unit
                            ? expressionToIR(statement.unit, instanceName)
                            : null
                    }
                };
        case "BroadcastStatement":
            return {
                op: statement.wait ? "broadcastAndWait" : "broadcast",
                fields: { message: statement.message }
            };
        case "ReturnStatement":
            return {
                op: "return",
                fields: {
                    value: statement.value
                        ? expressionToIR(statement.value, instanceName)
                        : null
                }
            };
        case "ExpressionStatement": {
            const expression = statement.expression;
            if (expression.type === "EventCallExpression") {
                return {
                    op: "event_call",
                    fields: {
                        name: expression.name,
                        args: expression.args.map(argument => expressionToIR(argument, instanceName))
                    }
                };
            }
            if (expression.type === "AssignmentExpression") {
                const right = expressionToIR(expression.value, instanceName);
                return {
                    op: "assign",
                    fields: {
                        name: assignmentTarget(expression.target, instanceName),
                        value: expression.operator === "="
                            ? right
                            : {
                                kind: "binary",
                                op: expression.operator.slice(0, -1),
                                left: expressionToIR(expression.target, instanceName),
                                right
                            }
                    }
                };
            }
            if (expression.type === "CallExpression") {
                if (functionNames.has(expression.name) ||
                    ["wait", "negative", "positive", "MessageExists"].includes(expression.name)) {
                    return toCallInstruction(expression.name, expression.args, instanceName);
                }
                return toCallInstruction(memberName(instanceName, expression.name), expression.args, instanceName);
            }
            if (expression.type === "MemberCallExpression") {
                const name = expression.target.type === "Identifier" && expression.target.name === "this"
                    ? memberName(instanceName, expression.name)
                    : {
                        kind: "member",
                        target: expressionToIR(expression.target, instanceName),
                        method: expression.name
                    };
                return toCallInstruction(name, expression.args, instanceName);
            }
            return {
                op: "expression",
                fields: { value: expressionToIR(expression, instanceName) }
            };
        }
    }
}
function functionMetadata(func, instanceName, functionNames) {
    return {
        name: func.name,
        strict: func.modifiers.includes("strict"),
        parameters: func.params.map(parameter => ({
            name: parameter.name,
            type: parameter.paramType,
            defaultValue: parameter.defaultValue
                ? expressionToIR(parameter.defaultValue, instanceName)
                : null
        })),
        returnType: func.returnType,
        code: func.body.map(statement => statementToIR(statement, instanceName, functionNames)),
        isPublic: func.modifiers.includes("public"),
        isPrivate: func.modifiers.includes("private")
    };
}
function eventName(event) {
    return event.name;
}
function compileProgram(program, spriteName, instanceName) {
    var _a;
    var _b, _c;
    const declarations = program.declarations;
    const functions = declarations.filter((declaration) => declaration.type === "FunctionDeclaration");
    const functionNames = new Set(functions.map(func => func.name));
    const globalVariables = {};
    const globalFunctions = {};
    const variables = {};
    const compiledFunctions = {};
    const events = {};
    for (const declaration of declarations) {
        if (declaration.type === "VariableDeclaration") {
            const output = variableMetadata(declaration);
            if (declaration.modifiers.includes("global")) {
                globalVariables[declaration.name] = output;
            }
            else {
                variables[declaration.name] = output;
            }
        }
        else if (declaration.type === "FunctionDeclaration") {
            const output = functionMetadata(declaration, instanceName, functionNames);
            if (declaration.modifiers.includes("global")) {
                globalFunctions[declaration.name] = output;
            }
            else {
                compiledFunctions[declaration.name] = output;
            }
        }
        else {
            const key = eventName(declaration);
            (_b = events[key]) !== null && _b !== void 0 ? _b : (events[key] = []);
            const filters = declaration.filters.map(filter => {
                if (filter.type === "Identifier")
                    return filter.name;
                if (filter.type === "StringLiteral")
                    return filter.value;
                if (filter.type === "MemberExpression")
                    return filter.name;
                throw new Error(`Unsupported event filter for '${key}'.`);
            });
            events[key].push([
                ...(filters.length > 0 ? [{ op: "comparator", args: filters }] : []),
                ...declaration.body.map(statement => statementToIR(statement, instanceName, functionNames))
            ]);
        }
    }
    return {
        version: (_c = (_a = program.options.find(option => option.name === "PaintScript")) === null || _a === void 0 ? void 0 : _a.value) !== null && _c !== void 0 ? _c : "0.1",
        globals: { variables: globalVariables, functions: globalFunctions },
        name: spriteName,
        instance: instanceName,
        variables,
        functions: compiledFunctions,
        events
    };
}
function compilePaintScript(spriteName, instanceName, source, filename = "script.pxs") {
    var _a;
    try {
        const program = (0, parser_1.parse)((0, lexer_1.lex)(source));
        const declaredInstance = (_a = program.options.find(option => option.name === "Sprite")) === null || _a === void 0 ? void 0 : _a.value.trim();
        if (!declaredInstance)
            throw new Error("Missing #Sprite metadata.");
        if (declaredInstance !== instanceName) {
            throw new Error(`Instance name '${instanceName}' does not match sprite metadata '${declaredInstance}'.`);
        }
        if (!program.options.some(option => option.name === "PaintScript")) {
            throw new Error("Missing #PaintScript metadata.");
        }
        return JSON.stringify(compileProgram(program, spriteName, instanceName));
    }
    catch (error) {
        const message = error instanceof Error ? error.message : String(error);
        return `!Error! Failed to compile PaintScript source (${filename}): ${message}`;
    }
}

}
  };
  const cache = {};
  function load(name) {
    name = name.replace(/^\.\//, '').replace(/\.js$/, '');
    if (cache[name]) return cache[name].exports;
    const module = { exports: {} };
    cache[name] = module;
    modules[name](module, module.exports, load);
    return module.exports;
  }
  compilePaintScript = load('compiler').compilePaintScript;
})();
