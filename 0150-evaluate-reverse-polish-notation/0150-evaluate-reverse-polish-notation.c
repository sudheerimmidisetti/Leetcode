int evalRPN(char** tokens, int tokensSize) {
    int top = -1;
    int st[10001];
    for (int i = 0; i < tokensSize; i++) {
        // tokens[i]--> single string
        char ch = tokens[i][0];
        int size = strlen(tokens[i]);
        if (size == 1 && (ch == '+' || ch == '-' || ch == '/' || ch == '*')) {
            int op2 = st[top--];
            int op1 = st[top--];
            int res = 0;
            if (ch == '+')
                res = op1 + op2;
            else if (ch == '-')
                res = op1 - op2;
            else if (ch == '*')
                res = op1 * op2;
            else if (ch == '/')
                res = op1 / op2;
            st[++top] = res;
        } else {
            st[++top] = atoi(tokens[i]);
        }
    }
    return st[top];
}