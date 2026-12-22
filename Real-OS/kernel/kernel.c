#define VGA_WIDTH 80

static volatile unsigned short *const vga = (volatile unsigned short *)0xB8000;

static void print_at(int row, int col, unsigned char color, const char *text)
{
    int pos = row * VGA_WIDTH + col;

    for (int i = 0; text[i] != '\0'; i++)
        vga[pos + i] = (unsigned short)(color << 8 | text[i]);
}

void kernel_main(void)
{
    print_at(2, 37, 0x1E, "PleaOS");
    print_at(3, 10, 0x1A, "Welcome to PleaOS! Everything is OK for now. Kernel halted.");
}