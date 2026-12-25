/*
 * The PleaOS shell, started by init. It asks for a command, reads one line and answers. It knows
 * exit (init starts a new shell), shutdown and restart; anything else is written back.
 */

#include <stdio.h>
#include <string.h>
#include <unistd.h>
#include <sys/reboot.h>

/**
 * Shows the message, writes unsaved data to the disk, then turns the computer off (RB_POWER_OFF)
 * or restarts it (RB_AUTOBOOT). The one second is for reading the message.
 */
static void shut_down(int action, const char *message)
{
    printf("%s\n", message);
    sync();
    sleep(1);

    if (reboot(action) != 0)
        perror("reboot");
}

int main(void)
{
    char line[128];

    printf("Shell started. My PID is %d\n", getpid());

    /* Ask, read a line, answer. */
    while (1) {
        printf("PleaOS> ");
        fflush(stdout);

        /* Ctrl+D ends the input; clear that and ask again. */
        if (fgets(line, sizeof(line), stdin) == NULL) {
            clearerr(stdin);
            continue;
        }

        line[strcspn(line, "\n")] = '\0';

        if (strcmp(line, "exit") == 0)
            return 0;
        else if (strcmp(line, "shutdown") == 0)
            shut_down(RB_POWER_OFF, "The system is shutting down...");
        else if (strcmp(line, "restart") == 0)
            shut_down(RB_AUTOBOOT, "The system is restarting...");
        else
            printf("You wrote %s\n", line);
    }
}
