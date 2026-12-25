/*
 * The PleaOS shell, started by init. It asks for a command, reads one line and splits it at the
 * spaces into a command and its parameters. It knows exit (init starts a new shell), shutdown and
 * restart; of anything else it prints the parts.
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

        /* The command is args[0], its parameters follow, NULL marks the end. */
        char *args[16];
        int count = 0;
        char *part = strtok(line, " ");

        while (part != NULL && count < 15) {
            args[count] = part;
            count++;
            part = strtok(NULL, " ");
        }

        args[count] = NULL;

        /* Nothing was typed, or only spaces. */
        if (count == 0)
            continue;

        if (strcmp(args[0], "exit") == 0)
            return 0;
        else if (strcmp(args[0], "shutdown") == 0)
            shut_down(RB_POWER_OFF, "The system is shutting down...");
        else if (strcmp(args[0], "restart") == 0)
            shut_down(RB_AUTOBOOT, "The system is restarting...");
        else {
            printf("Command: %s\n", args[0]);

            for (int i = 1; i < count; i++)
                printf("Parameter %d: %s\n", i, args[i]);
        }
    }
}
