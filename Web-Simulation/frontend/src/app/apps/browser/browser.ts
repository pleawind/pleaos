import {
  Component,
  DestroyRef,
  ElementRef,
  computed,
  inject,
  input,
  linkedSignal,
  signal,
  viewChild,
} from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';
import { OsAssetPipe } from '../../core/os-asset';
import { reportedUrl, toAddress, toPageUrl } from './address';

/**
 * The Browser app: a toolbar with an address bar, and the site in a frame, browsable
 * inside it.
 *
 * The site is on another origin, so the frame's address and history cannot be read:
 *  - The address bar shows the last address opened from PleaOS. Links followed inside the
 *    site change it only if the site reports its address itself (see `pageReported`).
 *    Back and Forward bring back the address of their step.
 *  - The page's own history holds the frame's steps too, so Back and Forward walk it, but
 *    only the steps seen to be added (its length changed): Back never leaves PleaOS. After
 *    going back one step and following a link the length stays the same; Forward then
 *    stays on but does nothing.
 *  - Some sites refuse to be shown in a frame; the real browser then shows its own error.
 *    The new tab button opens them outside PleaOS.
 */
@Component({
  selector: 'app-browser',
  imports: [OsAssetPipe],
  templateUrl: './browser.html',
  styleUrl: './browser.css',
  host: { '(window:message)': 'pageReported($event)' },
})
export class Browser {
  /** The home page: opened first, and again by Home. */
  readonly url = input.required<string>();

  private readonly sanitizer = inject(DomSanitizer);
  private readonly frame = viewChild.required<ElementRef<HTMLIFrameElement>>('frame');

  protected readonly frameUrl = computed(() => this.sanitizer.bypassSecurityTrustResourceUrl(this.url()));
  protected readonly backSteps = signal(0);
  protected readonly forwardSteps = signal(0);
  /** What the address bar shows while it is not being typed in. */
  protected readonly address = linkedSignal(() => toAddress(this.url()));
  /** The same page for the real browser: the way to open sites that refuse the frame. */
  protected readonly pageUrl = computed(() => `https://${this.address()}`);

  private seenLength = history.length;
  /** The address of each history step; the current one is at `backSteps`. */
  private readonly addresses: string[] = [];
  /** A page with another address was opened, and its history step is not seen yet. */
  private opening = false;

  constructor() {
    const timer = setInterval(() => this.countSteps(), 300);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  protected back(): void {
    if (this.backSteps() === 0) return;
    this.backSteps.update((n) => n - 1);
    this.forwardSteps.update((n) => n + 1);
    this.showStepAddress();
    history.back();
  }

  protected forward(): void {
    if (this.forwardSteps() === 0) return;
    this.forwardSteps.update((n) => n - 1);
    this.backSteps.update((n) => n + 1);
    this.showStepAddress();
    history.forward();
  }

  protected home(): void {
    this.open(this.url());
  }

  /** Enter or Go: opens what is typed in the address bar. */
  protected go(field: HTMLInputElement): void {
    const url = toPageUrl(field.value);
    if (url) this.open(url);
    this.resetField(field);
    field.blur();
  }

  /** Drops what was typed and shows the address of the page again. */
  protected resetField(field: HTMLInputElement): void {
    field.value = this.address();
  }

  /** The frame finished loading, so its history step, if any, is there by now. */
  protected loaded(): void {
    this.countSteps();
    // One step back, then a new page: the new step took the old one's place, same length.
    if (this.opening && this.forwardSteps() === 1) this.addSteps(1);
    this.opening = false;
    this.addresses[this.backSteps()] = this.address();
  }

  /** The site in the frame told its address: after a link or a step inside it. */
  protected pageReported(event: MessageEvent): void {
    if (event.source !== this.frame().nativeElement.contentWindow) return;
    const url = reportedUrl(event);
    if (!url) return;
    this.address.set(toAddress(url));
    // The history step may be seen a little later than the message; then it gets the address.
    setTimeout(() => {
      this.countSteps();
      if (!this.opening) this.addresses[this.backSteps()] = this.address();
    }, 300);
  }

  private open(url: string): void {
    this.countSteps();
    const address = toAddress(url);
    this.opening = address !== this.address();
    this.address.set(address);
    this.frame().nativeElement.src = url;
  }

  private showStepAddress(): void {
    this.opening = false;
    this.address.set(this.addresses[this.backSteps()] ?? this.address());
  }

  private countSteps(): void {
    const length = history.length;
    // A new step drops the ones ahead of it.
    if (length !== this.seenLength) this.addSteps(length - this.seenLength + this.forwardSteps());
    this.seenLength = length;
  }

  private addSteps(count: number): void {
    this.opening = false;
    this.addresses.length = Math.min(this.addresses.length, this.backSteps() + 1);
    this.backSteps.update((n) => n + count);
    this.forwardSteps.set(0);
    this.addresses[this.backSteps()] = this.address();
  }
}
