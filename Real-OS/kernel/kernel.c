/*
 * The PleaOS kernel. entry.asm calls kernel_main, which clears the screen and prints the welcome
 * text. Text goes straight to the VGA text memory (80 x 25, two bytes per cell: letter and color).
 * print_at writes at a fixed place; put_char, print and print_int continue at the cursor and
 * scroll. serial_print sends messages to the terminal that started QEMU.
 */

#define VGA_WIDTH 80
#define VGA_HEIGHT 25

static volatile unsigned short *const vga = (volatile unsigned short *)0xB8000;

/** Fills the screen with the color. Does not move the cursor. */
static void clear_screen(unsigned char color)
{
    for (int i = 0; i < VGA_WIDTH * VGA_HEIGHT; i++)
        vga[i] = (unsigned short)(color << 8 | ' ');
}

/** Sends one byte to an I/O port. */
static void outb(unsigned short port, unsigned char value)
{
    __asm__ volatile ("outb %0, %1" : : "a"(value), "Nd"(port));
}

/** Sends text to the serial port (COM1). */
static void serial_print(const char *text)
{
    for (int i = 0; text[i] != '\0'; i++)
        outb(0x3F8, (unsigned char)text[i]);
}

/** Prints text at a fixed place. Does not move the cursor or scroll. */
static void print_at(int row, int col, unsigned char color, const char *text)
{
    int pos = row * VGA_WIDTH + col;

    for (int i = 0; text[i] != '\0'; i++)
        vga[pos + i] = (unsigned short)(color << 8 | text[i]);
}

static int str_length(const char *text)
{
    int length = 0;

    while (text[length] != '\0')
        length++;

    return length;
}

static void print_centered(int row, unsigned char color, const char *text)
{
    int col = (VGA_WIDTH - str_length(text)) / 2;
    print_at(row, col, color, text);
}

static int cursor_row = 6;
static int cursor_col = 0;

/** Moves every row up by one and clears the last row. */
static void scroll(unsigned char color)
{
    // move every row up by one
    for (int i = 0; i < VGA_WIDTH * (VGA_HEIGHT - 1); i++)
        vga[i] = vga[i + VGA_WIDTH];

    // clear the last row
    for (int i = VGA_WIDTH * (VGA_HEIGHT - 1); i < VGA_WIDTH * VGA_HEIGHT; i++)
        vga[i] = (unsigned short)(color << 8 | ' ');

    cursor_row = VGA_HEIGHT - 1;
}

/** Prints one character at the cursor; wraps and scrolls when needed. */
static void put_char(unsigned char color, char c)
{
    if (c == '\n') {
        cursor_row++;
        cursor_col = 0;
         if (cursor_row == VGA_HEIGHT)
            scroll(color);
        return;
    }

    vga[cursor_row * VGA_WIDTH + cursor_col] = (unsigned short)(color << 8 | c);
    cursor_col++;
    if (cursor_col == VGA_WIDTH)
        put_char(color, '\n');
}

static void print(unsigned char color, const char *text)
{
    for (int i = 0; text[i] != '\0'; i++)
        put_char(color, text[i]);
}

/** Prints an unsigned number in decimal. */
static void print_int(unsigned char color, unsigned int number)
{
    char digits[10];
    int count = 0;

    do {
        digits[count] = (char)('0' + number % 10);  // last digit
        number = number / 10;                       // drop it
        count++;
    } while (number != 0);

    while (count > 0) {
        count--;
        put_char(color, digits[count]);             // read backwards
    }
}

/** Prints an unsigned number in hexadecimal. */
static void print_hex(unsigned char color, unsigned int number)
{
    char digits[8];                         // 32 bits = at most 8 hex digits
    int count = 0;

    do {
        unsigned int digit = number % 16;   // the remainder

        if (digit < 10)
            digits[count] = (char)('0' + digit);
        else
            digits[count] = (char)('A' + digit - 10);

        number = number / 16;
        count++;
    } while (number != 0);

    while (count > 0) {                     // read backwards
        count--;
        put_char(color, digits[count]);
    }
}

void kernel_main(void)
{
    clear_screen(0x1F);
    print_centered(2, 0x1E, "PleaOS");
    print_centered(3, 0x1A, "Welcome to PleaOS!");
    print_centered(4, 0x1A, "Everything is OK for now. Kernel halted.");
    print(0x1F, "Hello ");
    print(0x1F, "World\n");
    print(0x1F, "Second line");
    print(0x1F, "\nNumber: ");
    print_int(0x1F, 42);
    print(0x1F, "\nHex: ");
    print_hex(0x1F, 255);
    serial_print("Hello from PleaOS kernel!\n");
}