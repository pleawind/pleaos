/*
 * The first program of PleaOS. The Linux kernel starts it as process 1 when it has finished
 * booting; every other program will be started from here. It must never end: if process 1 ends,
 * the kernel stops with a panic.
 */

#include <string.h>
#include <stdio.h>
#include <unistd.h>
#include <sys/mount.h>
#include <sys/reboot.h>
#include <sys/stat.h>

/** Creates the folder and attaches one of the kernel's file systems to it. */
static void mount_fs(const char *type, const char *path)
{
    mkdir(path, 0755);

    if (mount(type, path, type, 0, NULL) != 0)
        perror(path);
}


/** Prints the first line of a file. */
static void print_first_line(const char *path)
{
    char text[256];
    FILE *file = fopen(path, "r");

    if (file == NULL) {
        perror(path);
        return;
    }

    if (fgets(text, sizeof(text), file) != NULL)
        printf("%s", text);

    fclose(file);
}

/** Tells the user, saves what is waiting to be written, then turns off or restarts. */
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

    printf("Hello from PleaOS! My PID is %d\n", getpid());

    mount_fs("proc", "/proc");
    mount_fs("sysfs", "/sys");
    mount_fs("devtmpfs", "/dev");

    print_first_line("/proc/version");
    print_first_line("/proc/meminfo");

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

        if (strcmp(line, "shutdown") == 0)
            shut_down(RB_POWER_OFF, "The system is shutting down...");
        else if (strcmp(line, "restart") == 0)
            shut_down(RB_AUTOBOOT, "The system is restarting...");
        else
            printf("You wrote %s\n", line);
    }
}