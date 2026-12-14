import { Component, ElementRef, inject, input, signal } from '@angular/core';
import { OsAssetPipe } from '../../core/os-asset';
import { DesktopService } from '../../core/desktop.service';

/** How much of a dragged window stays on screen sideways, as in PleaOS. */
const MIN_VISIBLE = 100;

interface Box {
  x: number;
  y: number;
  w: number;
  h: number;
}

/**
 * A PleaOS window: the title bar, its three buttons and a frame for the app inside
 * (content projection). It is dragged by the title bar and maximized by its button or a
 * double click on the title bar; dragging a maximized window restores it under the cursor.
 *
 * Its first place comes from the page that holds it, through the CSS variables
 * `--win-top`, `--win-left`, `--win-right` and `--win-bottom` set on this element.
 */
@Component({
  selector: 'app-os-window',
  imports: [OsAssetPipe],
  templateUrl: './os-window.html',
  styleUrl: './os-window.css',
  host: {
    role: 'dialog',
    '[attr.aria-label]': 'title()',
    '[class.maximized]': 'maximized()',
    '[class.dragging]': 'dragging()',
    '[class.moved]': 'box() !== null',
    '[style.left.px]': 'maximized() ? null : box()?.x',
    '[style.top.px]': 'maximized() ? null : box()?.y',
    '[style.width.px]': 'maximized() ? null : box()?.w',
    '[style.height.px]': 'maximized() ? null : box()?.h',
    '(window:resize)': 'keepOnScreen()',
    '(document:pointermove)': 'drag($event)',
    '(document:pointerup)': 'endDrag()',
    '(document:pointercancel)': 'endDrag()',
  },
})
export class OsWindow {
  readonly title = input.required<string>();
  readonly minimizable = input(true);
  readonly closable = input(true);

  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef).nativeElement;
  private readonly desktop = inject(DesktopService);

  /** Where it is once moved by hand; null: its first place from the stylesheet. */
  protected readonly box = signal<Box | null>(null);
  protected readonly maximized = signal(false);
  protected readonly dragging = signal(false);
  private grab = { x: 0, y: 0 };

  protected toggleMaximize(): void {
    this.maximized.update((m) => !m);
  }

  protected startDrag(event: PointerEvent): void {
    if (event.button !== 0 || (event.target as HTMLElement).closest('button')) return;
    const area = this.desktop.area();
    let rect = this.host.getBoundingClientRect();

    if (this.maximized()) {
      // As in Windows: dragging a maximized window restores it under the cursor.
      const restored = this.box() ?? this.firstBox();
      const share = (event.clientX - rect.left) / rect.width;
      this.maximized.set(false);
      rect = new DOMRect(event.clientX - restored.w * share, area.top, restored.w, restored.h);
    }

    this.box.set({ x: rect.left - area.left, y: rect.top - area.top, w: rect.width, h: rect.height });
    this.grab = { x: event.clientX - rect.left, y: event.clientY - rect.top };
    this.dragging.set(true);
    event.preventDefault();
  }

  protected drag(event: PointerEvent): void {
    const box = this.box();
    if (!this.dragging() || !box) return;
    const area = this.desktop.area();
    this.box.set(
      this.clamp({ ...box, x: event.clientX - area.left - this.grab.x, y: event.clientY - area.top - this.grab.y }),
    );
  }

  protected endDrag(): void {
    this.dragging.set(false);
  }

  protected keepOnScreen(): void {
    const box = this.box();
    if (box) this.box.set(this.clamp(box));
  }

  /** Sideways some of it stays on screen; the title bar stays between the top and the taskbar. */
  private clamp(box: Box): Box {
    const area = this.desktop.area();
    const titleBar = this.host.querySelector('.title-bar')?.getBoundingClientRect().height ?? 0;
    return {
      ...box,
      x: Math.min(Math.max(box.x, MIN_VISIBLE - box.w), area.width - MIN_VISIBLE),
      y: Math.min(Math.max(box.y, 0), this.desktop.floor() - titleBar),
    };
  }

  /** Its size and place as the stylesheet first lays it out (measured with the classes taken off). */
  private firstBox(): Box {
    const classes = ['maximized', 'moved'].filter((c) => this.host.classList.contains(c));
    const style = this.host.getAttribute('style');
    this.host.classList.remove(...classes);
    this.host.removeAttribute('style');
    const area = this.desktop.area();
    const rect = this.host.getBoundingClientRect();
    this.host.classList.add(...classes);
    if (style !== null) this.host.setAttribute('style', style);
    return { x: rect.left - area.left, y: rect.top - area.top, w: rect.width, h: rect.height };
  }
}
