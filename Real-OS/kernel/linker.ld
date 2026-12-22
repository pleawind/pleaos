/*
 * Where the kernel's parts go in memory. It starts at 1 MiB, above the area the BIOS and VGA use.
 * The Multiboot header comes first: the bootloader looks for it only in the file's first 8 KiB.
 */

ENTRY(_start)

SECTIONS
{
    . = 1M;
    .multiboot : { *(.multiboot) }
    .text      : { *(.text) }
    .rodata    : { *(.rodata*) }
    .data      : { *(.data) }
    .bss       : { bss_start = .; *(.bss) bss_end = .; }
}