import { Injectable } from '@angular/core';

/**
 * Where the desktop and the taskbar are on the page. The desktop and the taskbar register
 * themselves; windows ask it how far they may be moved.
 */
@Injectable({ providedIn: 'root' })
export class DesktopService {
  private desktop?: HTMLElement;
  private taskbar?: HTMLElement;

  registerDesktop(element: HTMLElement): void {
    this.desktop = element;
  }

  registerTaskbar(element: HTMLElement): void {
    this.taskbar = element;
  }

  /** The desktop's rectangle on the page. */
  area(): DOMRect {
    return this.desktop?.getBoundingClientRect() ?? new DOMRect(0, 0, innerWidth, innerHeight);
  }

  /** The taskbar's top line, from the desktop's top. */
  floor(): number {
    const area = this.area();
    return this.taskbar ? this.taskbar.getBoundingClientRect().top - area.top : area.height;
  }
}
