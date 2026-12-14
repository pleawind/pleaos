import { Pipe, PipeTransform } from '@angular/core';

/** A file under public/os, relative to the app's base href. */
export function osAsset(path: string): string {
  return `os/${path}`;
}

/** Template form of {@link osAsset}: `[src]="'icons/Icon_Folder.png' | osAsset"`. */
@Pipe({ name: 'osAsset' })
export class OsAssetPipe implements PipeTransform {
  transform(path: string): string {
    return osAsset(path);
  }
}
