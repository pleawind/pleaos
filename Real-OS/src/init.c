/*
 * The first program of PleaOS, started by the Linux kernel as process 1. It connects the kernel's
 * own folders (/proc, /sys, /dev), prepares the terminal for UTF-8, shows the kernel version and the
 * memory, then starts the shell and stays behind it: when the shell ends, it is started again. It
 * must never end itself; if process 1 ends, the kernel stops with a panic.
 */

#include <stdio.h>
#include <unistd.h>
#include <sys/mount.h>
#include <sys/stat.h>
#include <sys/wait.h>
#include <termios.h>

/** Creates the folder and mounts one of the kernel's file systems on it. An error is only printed. */
static void mount_fs(const char *type, const char *path)
{
    mkdir(path, 0755);

    if (mount(type, path, type, 0, NULL) != 0)
        perror(path);
}

/** Prints the first line of a file, at most 255 characters of it. */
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

/** Tells the terminal that a letter can be more than one byte, so Backspace deletes all of it. */
static void enable_utf8(void)
{
    struct termios settings;

    if (tcgetattr(STDIN_FILENO, &settings) != 0) {
        perror("tcgetattr");
        return;
    }

    settings.c_iflag |= IUTF8;

    if (tcsetattr(STDIN_FILENO, TCSANOW, &settings) != 0)
        perror("tcsetattr");
}

int main(void)
{
    printf("Hello from PleaOS! My PID is %d\n", getpid());

    mount_fs("proc", "/proc");
    mount_fs("sysfs", "/sys");
    mount_fs("devtmpfs", "/dev");

    enable_utf8();
    print_first_line("/proc/version");
    print_first_line("/proc/meminfo");

    /* fork makes a copy of init (pid is 0 in the copy), execl turns the copy into the shell. */
    while (1) {
        pid_t pid = fork();

        if (pid == 0) {
            execl("/bin/shell", "shell", NULL);

            /* Only reached when the shell could not be started. */
            perror("/bin/shell");
            _exit(1);
        }

        waitpid(pid, NULL, 0);
        printf("The shell ended, starting it again.\n");
        sleep(1);
    }
}
