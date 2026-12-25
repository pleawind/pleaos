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

/**
 * Splits the line into words, puts them in args and returns how many there are. A space ends a
 * word, but not between two " marks; the marks themselves are left out.
 */
static int split_line(char *line, char *args[])
{
    int count = 0;
    int in_word = 0;
    int in_quotes = 0;
    char *to = line;

    for (char *from = line; *from != '\0'; from++) {
        if (*from == ' ' && !in_quotes) {
            if (in_word) {
                *to = '\0';
                to++;
                in_word = 0;
            }
            continue;
        }

        if (!in_word) {
            if (count == 15)
                break;

            args[count] = to;
            count++;
            in_word = 1;
        }

        if (*from == '"') {
            in_quotes = !in_quotes;
        } else {
            *to = *from;
            to++;
        }
    }

    *to = '\0';
    args[count] = NULL;
    return count;
}

int main(void)
{
    char line[128];

    printf("Shell started. My PID is %d\n", getpid());

    /* Ask, read a line, run it. */
    while (1) {
        char folder[256];

        if (getcwd(folder, sizeof(folder)) == NULL)
            strcpy(folder, "?");

        /* The prompt has no line end, so without fflush it could stay in the buffer unseen. */
        printf("PleaOS %s> ", folder);
        fflush(stdout);

        /* Ctrl+D ends the input; clear that and ask again. */
        if (fgets(line, sizeof(line), stdin) == NULL) {
            clearerr(stdin);
            continue;
        }

        /* fgets keeps the Enter at the end of the line; cut it off. */
        line[strcspn(line, "\n")] = '\0';

        /* The command is args[0], its parameters follow, NULL marks the end. */
        char *args[16];
        int count = split_line(line, args);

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
            /* Must run in the shell itself: a program could only change its own folder. */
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
