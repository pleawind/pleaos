/*
 * The echo program, started by the shell: prints its parameters with one space between them, then
 * ends the line. Without parameters it prints an empty line.
 */

#include <stdio.h>

int main(int argc, char *argv[])
{
    /* argv is the args list of the shell. argv[0] is the name of the program, so start at 1. */
    for (int i = 1; i < argc; i++) {
        /* The space goes before every word but the first, so none is left at the end. */
        if (i > 1)
            printf(" ");

        printf("%s", argv[i]);
    }

    printf("\n");
    return 0;
}
