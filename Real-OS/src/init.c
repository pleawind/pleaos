/*
 * The first program of PleaOS. The Linux kernel starts it as process 1 when it has finished
 * booting; every other program will be started from here. It must never end: if process 1 ends,
 * the kernel stops with a panic.
 */

#include <string.h>
#include <stdio.h>
#include <unistd.h>

int main(void)
{
    char line[128];

    printf("Hello from PleaOS! My PID is %d\n", getpid());

    /* Ask, read a line, answer. Never ends. */
    while (1) {
        printf("PleaOS> ");
        fflush(stdout);

        /* Ctrl+D ends the input; clear that and ask again. */
        if (fgets(line, sizeof(line), stdin) == NULL) {
        clearerr(stdin);
        continue;
        }

        line[strcspn(line, "\n")] = '\0';
        printf("You wrote %s\n", line);
    }
}
