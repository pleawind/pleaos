# 🖥️ PleaOS — Web Simulation (Angular)

> **⚠️ Status: Temporarily Suspended**  
> Active development on this web version is currently paused while primary focus is shifted to the Unity version.

## 📖 About
A Windows XP–inspired web interface built with Angular to run directly in a browser, recreating the **PleaOS** operating system simulation.

## 🚧 Project Roadmap & Status
- **Unity Simulation:** 🟢 Active Development
- **Web Simulation (Angular):** 🟡 On Hold / Suspended

## 🛠️ Running it
Needs Node.js 22.22.3+, 24.15+ or 26+ (Angular 22).

```bash
cd frontend
npm install
npm start        # dev server at http://localhost:4200
npm run build    # production build in dist/frontend/browser
```

The code is split by part, each with its own `.ts`, `.html` and `.css`; images live in `public/os/`.

```text
src/app/
├── app.*                  # The desktop: puts the parts together
├── core/                  # osAsset() path helper, DesktopService (desktop and taskbar bounds)
├── desktop/               # desktop-icons, notice
├── window/os-window/      # A draggable, maximizable window; the app goes inside it
├── apps/browser/          # The Browser app: toolbar and the site in a frame
└── taskbar/               # taskbar (Start button, window buttons), tray (icons, clock)
```

Sizes are in the Unity scene's units: `--u` is one unit of its 1920 x 1080 screen (`src/styles.css`).

## Address bar of the Browser app

A browser does not let PleaOS see which page a site in the window is on, so links followed inside a site do not change the address bar. A site can report its address itself; add this to the `<head>` of its pages:

```html
<script>
  if (window.parent !== window) {
    const tell = () => window.parent.postMessage({ type: 'pleaos:address', url: location.href }, '*');
    window.addEventListener('pageshow', tell);
    window.addEventListener('popstate', tell);
    window.navigation?.addEventListener('currententrychange', tell);
  }
</script>
```

PleaOS accepts only addresses on the site's own domain.

---
*Check back later for updates once the main Unity build reaches its next milestone.*
