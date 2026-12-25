/*
 * The PleaOS shell, started by init. It asks for a command, reads one line and splits it at the
 * spaces into a command and its parameters. The commands it knows are listed by help; anything else
 * is started as a program, and the shell waits until it ends.
 */

#include <stdio.h>
#include <string.h>
#include <unistd.h>
#include <sys/reboot.h>
#include <sys/wait.h>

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
        char folder[256];

        if (getcwd(folder, sizeof(folder)) == NULL)
            strcpy(folder, "?");

        printf("PleaOS %s> ", folder);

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
        else if (strcmp(args[0], "cd") == 0) {
            if (count < 2)
                printf("Write a folder after cd, for example: cd /proc\n");
            else if (chdir(args[1]) != 0)
                perror(args[1]);
        }
        else if (strcmp(args[0], "help") == 0) {
            printf( "cd <folder>   goes to a folder\n"
                    "exit          closes the shell, a new one starts\n"
                    "help          shows this list\n"
                    "restart       restarts the computer\n"
                    "shutdown      turns the computer off\n"
                );
        }
        else {
            /* The copy becomes the program; a name without / is looked up in /bin. */
            pid_t pid = fork();

            if (pid == 0) {
                execvp(args[0], args);

                /* Only reached when the program could not be started. */
                perror(args[0]);
                _exit(1);
            }

            waitpid(pid, NULL, 0);
        }
    }
}
