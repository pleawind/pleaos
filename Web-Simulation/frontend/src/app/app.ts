import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { DomSanitizer } from '@angular/platform-browser';

const SITE_URL = 'https://ataernn.com';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly siteUrl = SITE_URL;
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

  constructor() {
    const timer = setInterval(() => this.now.set(new Date()), 15_000);
    inject(DestroyRef).onDestroy(() => clearInterval(timer));
  }

  /** A file under public/os, relative to the app's base href. */
  protected os(path: string): string {
    return `os/${path}`;
  }
}
