/*
 * The cat program, started by the shell: prints a whole file.
 */

#include <stdio.h>

int main(int argc, char *argv[])
{
    char text[256];

    /* argv[0] is the name of the program, so a file name makes argc at least 2. */
    if (argc < 2) {
        printf("Write a file after cat, for example: cat /proc/version\n");
        return 1;
    }

    FILE *file = fopen(argv[1], "r");

    if (file == NULL) {
        perror(argv[1]);
        return 1;
    }

    /* fgets goes on where it stopped and gives NULL at the end of the file. */
    while (fgets(text, sizeof(text), file) != NULL) {
        printf("%s", text);
    }

    fclose(file);
    return 0;
}
