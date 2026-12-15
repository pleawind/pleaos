const SEARCH_URL = 'https://www.bing.com/search?q=';

/**
 * The page to open for what was typed in the address bar: a web address, with or without
 * https://, or else a search for the words. Null when nothing was typed.
 *
 * Only https is opened: PleaOS is served over it, and a browser blocks http pages inside
 * an https one. Bing is used because it is a search engine that can be shown in a frame.
 */
export function toPageUrl(typed: string): string | null {
  const text = typed.trim();
  if (!text) return null;
  const address = text.replace(/^https?:\/\//i, '');
  const hasScheme = address !== text;
  if (!/\s/.test(text) && (hasScheme || /^[^/?#@]+\.[^/?#@.]/.test(address))) {
    const url = `https://${address}`;
    if (URL.canParse(url)) return new URL(url).href;
  }
  return SEARCH_URL + encodeURIComponent(text);
}

/** How the address bar writes a page's URL: without https:// and the closing slash. */
export function toAddress(url: string): string {
  return url.replace(/^https:\/\//, '').replace(/^([^/?#]+)\/$/, '$1');
}

/**
 * The address a site in the frame reports with a `{ type: 'pleaos:address', url }` message,
 * or null for any other message. A site can only report its own pages, so it cannot make
 * the address bar show another site's name.
 */
export function reportedUrl(event: MessageEvent): string | null {
  const { type, url } = event.data ?? {};
  if (type !== 'pleaos:address' || typeof url !== 'string' || !URL.canParse(url)) return null;
  const page = new URL(url);
  return page.protocol === 'https:' && page.origin === event.origin ? page.href : null;
}
