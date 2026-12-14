import { Component, ElementRef, inject, input } from '@angular/core';
import { OsAssetPipe } from '../../core/os-asset';
import { DesktopService } from '../../core/desktop.service';
import { Tray } from '../tray/tray';

/** One button on the taskbar for an open window. */
export interface TaskbarItem {
  title: string;
  icon: string;
  active: boolean;
}

/** The taskbar: the Start button, a button per open window, and the tray. */
@Component({
  selector: 'app-taskbar',
  imports: [OsAssetPipe, Tray],
  templateUrl: './taskbar.html',
  styleUrl: './taskbar.css',
})
export class Taskbar {
  readonly items = input<TaskbarItem[]>([]);

  constructor() {
    inject(DesktopService).registerTaskbar(inject<ElementRef<HTMLElement>>(ElementRef).nativeElement);
  }
}
