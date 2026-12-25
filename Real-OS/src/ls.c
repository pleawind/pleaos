/*
 * The ls program, started by the shell: lists what is in a folder, one name per line. Without a
 * folder it lists the one the user is in.
 */

#include <dirent.h>
#include <stdio.h>

int main(int argc, char *argv[])
{
    /* "." is the folder the program was started in; it comes from the shell. */
    const char *path = ".";

    if (argc > 1)
        path = argv[1];

    DIR *folder = opendir(path);

    if (folder == NULL) {
        perror(path);
        return 1;
    }

    struct dirent *entry;

    /* readdir gives the next entry of the folder, and NULL after the last one. */
    while ((entry = readdir(folder)) != NULL) {
        /* Names that start with a dot are hidden, also . (this folder) and .. (the one above). */
        if (entry->d_name[0] == '.')
            continue;

        printf("%s\n", entry->d_name);
    }

    closedir(folder);
    return 0;
}
