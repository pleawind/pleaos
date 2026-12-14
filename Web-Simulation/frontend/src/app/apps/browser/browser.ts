import { Component, DestroyRef, ElementRef, computed, inject, input, signal, viewChild } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { OsAssetPipe } from '../../core/os-asset';

/**
 * The Browser app: a toolbar and the site in a frame, browsable inside it.
 *
 * The site is on another origin, so the frame's address and history cannot be read. The
 * page's own history holds the frame's steps too, so Back and Forward walk it, but only
 * the steps seen to be added (its length grew): Back never leaves PleaOS. After going
 * back and opening another page the length may stay the same; Forward then stays on but
 * does nothing.
 */
@Component({
  selector: 'app-browser',
  imports: [OsAssetPipe],
  templateUrl: './browser.html',
  styleUrl: './browser.css',
})
export class Browser {
  /** The home page; Home and Go load it again. */
  readonly url = input.required<string>();
  /** What the address bar shows. */
  readonly address = input.required<string>();

  private readonly sanitizer = inject(DomSanitizer);
  private readonly frame = viewChild.required<ElementRef<HTMLIFrameElement>>('frame');

  protected readonly frameUrl = computed(() => this.sanitizer.bypassSecurityTrustResourceUrl(this.url()));
  protected readonly backSteps = signal(0);
  protected readonly forwardSteps = signal(0);
  private seenLength = history.length;

  constructor() {
    const timer = setInterval(() => this.countSteps(), 300);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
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

  protected home(): void {
    this.frame().nativeElement.src = this.url();
  }

  private countSteps(): void {
    const length = history.length;
    if (length > this.seenLength) {
      this.backSteps.update((n) => n + length - this.seenLength);
      this.forwardSteps.set(0);
    }
    this.seenLength = length;
  }
}
