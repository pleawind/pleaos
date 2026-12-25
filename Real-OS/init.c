/*
 * The first program of PleaOS. The Linux kernel starts it as process 1 when it has finished
 * booting; every other program will be started from here. It must never end: if process 1 ends,
 * the kernel stops with a panic.
 */

#include <stdio.h>
#include <unistd.h>

int main(void)
{
    printf("Hello from PleaOS! My PID is %d\n", getpid());

    /* Sleep instead of ending; pause() waits without using the CPU. */
    while (1)
        pause();
}
