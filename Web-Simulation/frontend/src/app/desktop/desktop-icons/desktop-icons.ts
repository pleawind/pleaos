import { Component, input } from '@angular/core';
import { OsAssetPipe } from '../../core/os-asset';

/** One icon on the desktop; `icon` is a path under public/os. */
export interface DesktopIcon {
  label: string;
  icon: string;
}

/** The desktop's icon column, top left. */
@Component({
  selector: 'app-desktop-icons',
  imports: [OsAssetPipe],
  templateUrl: './desktop-icons.html',
  styleUrl: './desktop-icons.css',
})
export class DesktopIcons {
  readonly icons = input<DesktopIcon[]>([]);
}
