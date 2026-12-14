import { Component, DestroyRef, ElementRef, computed, inject, signal, viewChild } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';

const SITE_URL = 'https://ataernn.com';

/** How much of a dragged window stays on screen sideways, as in PleaOS. */
const MIN_VISIBLE = 100;

interface Box {
  x: number;
  y: number;
  w: number;
  h: number;
}

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
  host: {
    '(window:resize)': 'keepOnScreen()',
    '(document:pointermove)': 'drag($event)',
    '(document:pointerup)': 'endDrag()',
    '(document:pointercancel)': 'endDrag()',
  },
})
export class App {
  protected readonly siteFrame = inject(DomSanitizer).bypassSecurityTrustResourceUrl(SITE_URL);

  protected readonly desktopIcons = [
    { label: 'This PC', icon: 'icons/Icon_ThisPC.png' },
    { label: 'Browser', icon: 'icons/Icon_Browser.png' },
    { label: 'Images', icon: 'icons/Icon_Folder.png' },
  ];

  protected readonly now = signal(new Date());
  protected readonly clock = computed(() =>
    this.now().toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' }),
  );

  // ---------- Window ----------

  private readonly desktop = viewChild.required<ElementRef<HTMLElement>>('desktop');
  private readonly window = viewChild.required<ElementRef<HTMLElement>>('window');
  private readonly taskbar = viewChild.required<ElementRef<HTMLElement>>('taskbar');
  private readonly frame = viewChild.required<ElementRef<HTMLIFrameElement>>('frame');

  /** Where the window is once it has been moved; null: its place in the stylesheet. */
  protected readonly box = signal<Box | null>(null);
  protected readonly maximized = signal(false);
  protected readonly dragging = signal(false);
  private grab = { x: 0, y: 0 };

  // ---------- Browser history ----------
  // The site is on another origin, so its history cannot be read; the page's own history
  // holds the frame's steps too. Only steps seen to be added are walked, so Back never
  // leaves PleaOS.
  private seenLength = history.length;
  protected readonly backSteps = signal(0);
  protected readonly forwardSteps = signal(0);

  constructor() {
    const clock = setInterval(() => this.now.set(new Date()), 15_000);
    const steps = setInterval(() => this.countSteps(), 300);
    inject(DestroyRef).onDestroy(() => {
      clearInterval(clock);
      clearInterval(steps);
    });
  }

  /** A file under public/os, relative to the app's base href. */
  protected os(path: string): string {
    return `os/${path}`;
  }

  protected toggleMaximize(): void {
    this.maximized.update((m) => !m);
  }

  protected startDrag(event: PointerEvent): void {
    if (event.button !== 0 || (event.target as HTMLElement).closest('button')) return;
    const area = this.desktop().nativeElement.getBoundingClientRect();
    let rect = this.window().nativeElement.getBoundingClientRect();

    if (this.maximized()) {
      // As in Windows: dragging a maximized window restores it under the cursor.
      const restored = this.box() ?? this.defaultBox();
      const share = (event.clientX - rect.left) / rect.width;
      this.maximized.set(false);
      rect = new DOMRect(
        event.clientX - restored.w * share,
        area.top,
        restored.w,
        restored.h,
      );
    }

    this.box.set({ x: rect.left - area.left, y: rect.top - area.top, w: rect.width, h: rect.height });
    this.grab = { x: event.clientX - rect.left, y: event.clientY - rect.top };
    this.dragging.set(true);
    event.preventDefault();
  }

  protected drag(event: PointerEvent): void {
    if (!this.dragging()) return;
    const area = this.desktop().nativeElement.getBoundingClientRect();
    const box = this.box()!;
    this.box.set(this.clamp({ ...box, x: event.clientX - area.left - this.grab.x, y: event.clientY - area.top - this.grab.y }));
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
    const area = this.desktop().nativeElement.getBoundingClientRect();
    const floor = this.taskbar().nativeElement.getBoundingClientRect().top - area.top;
    const title = this.window().nativeElement.querySelector('.title-bar')!.getBoundingClientRect().height;
    return {
      ...box,
      x: Math.min(Math.max(box.x, MIN_VISIBLE - box.w), area.width - MIN_VISIBLE),
      y: Math.min(Math.max(box.y, 0), floor - title),
    };
  }

  /** The window's size and place as the stylesheet lays it out. */
  private defaultBox(): Box {
    const element = this.window().nativeElement;
    const keep = this.box();
    const max = this.maximized();
    this.box.set(null);
    element.classList.remove('maximized');
    const area = this.desktop().nativeElement.getBoundingClientRect();
    const rect = element.getBoundingClientRect();
    if (max) element.classList.add('maximized');
    this.box.set(keep);
    return { x: rect.left - area.left, y: rect.top - area.top, w: rect.width, h: rect.height };
  }

  // ---------- Browser ----------

  private countSteps(): void {
    const length = history.length;
    if (length > this.seenLength) {
      this.backSteps.update((n) => n + length - this.seenLength);
      this.forwardSteps.set(0);
    }
    this.seenLength = length;
  }

  protected back(): void {
    if (this.backSteps() === 0) return;
    this.backSteps.update((n) => n - 1);
    this.forwardSteps.update((n) => n + 1);
    history.back();
  }

  protected forward(): void {
    if (this.forwardSteps() === 0) return;
    this.forwardSteps.update((n) => n - 1);
    this.backSteps.update((n) => n + 1);
    history.forward();
  }

  /** Home and Go: the site's home page again. */
  protected home(): void {
    this.frame().nativeElement.src = SITE_URL;
  }
}
