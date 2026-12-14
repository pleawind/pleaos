import { Component, input } from '@angular/core';
import { OsAssetPipe } from '../../core/os-asset';

/**
 * The "under construction" notice in the desktop's top-right corner, with the PleaOS name,
 * the version and a short note, like the edition lines Windows writes on the desktop.
 * It sits behind the windows.
 */
@Component({
  selector: 'app-notice',
  imports: [OsAssetPipe],
  templateUrl: './notice.html',
  styleUrl: './notice.css',
  host: { role: 'status' },
})
export class Notice {
  readonly version = input.required<string>();
}
