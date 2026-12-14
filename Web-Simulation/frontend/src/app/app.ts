import { Component, ElementRef, inject } from '@angular/core';
import { osAsset } from './core/os-asset';
import { DesktopService } from './core/desktop.service';
import { DesktopIcon, DesktopIcons } from './desktop/desktop-icons/desktop-icons';
import { Notice } from './desktop/notice/notice';
import { OsWindow } from './window/os-window/os-window';
import { Browser } from './apps/browser/browser';
import { Taskbar, TaskbarItem } from './taskbar/taskbar/taskbar';

/**
 * The PleaOS desktop: the wallpaper, and on it the icons, the notice, the windows and the
 * taskbar. It only puts the parts together; each part lives in its own folder.
 */
@Component({
  selector: 'app-root',
  imports: [DesktopIcons, Notice, OsWindow, Browser, Taskbar],
  templateUrl: './app.html',
  styleUrl: './app.css',
  host: {
    role: 'main',
    '[style.background-image]': 'wallpaper',
  },
})
export class App {
  protected readonly wallpaper = `url(${osAsset('background.jpg')})`;
  protected readonly version = 'v0.0.1 Alpha version';
  protected readonly site = { url: 'https://ataernn.com', address: 'ataernn.com' };

  protected readonly desktopIcons: DesktopIcon[] = [
    { label: 'This PC', icon: 'icons/Icon_ThisPC.png' },
    { label: 'Browser', icon: 'icons/Icon_Browser.png' },
    { label: 'Images', icon: 'icons/Icon_Folder.png' },
  ];

  protected readonly taskbarItems: TaskbarItem[] = [
    { title: 'Browser', icon: 'icons/Icon_Browser.png', active: true },
  ];

  constructor() {
    inject(DesktopService).registerDesktop(inject<ElementRef<HTMLElement>>(ElementRef).nativeElement);
  }
}
