import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { OsAssetPipe } from '../../core/os-asset';

/** The system tray: PleaGuard, network, sound and notification icons, and the clock. */
@Component({
  selector: 'app-tray',
  imports: [OsAssetPipe],
  templateUrl: './tray.html',
  styleUrl: './tray.css',
})
export class Tray {
  protected readonly now = signal(new Date());
  protected readonly clock = computed(() =>
    this.now().toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' }),
  );

  constructor() {
    const timer = setInterval(() => this.now.set(new Date()), 15_000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }
}
