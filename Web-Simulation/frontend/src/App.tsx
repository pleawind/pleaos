import { useEffect, useState } from 'react'
import './App.css'

const os = (path: string) => `${import.meta.env.BASE_URL}os/${path}`

const SITE_URL = 'https://ataernn.com'

const DESKTOP_ICONS = [
  { label: 'This PC', icon: 'icons/Icon_ThisPC.png' },
  { label: 'Browser', icon: 'icons/Icon_Browser.png' },
  { label: 'Images', icon: 'icons/Icon_Folder.png' },
]

function App() {
  const [now, setNow] = useState(() => new Date())

  useEffect(() => {
    const timer = setInterval(() => setNow(new Date()), 15_000)
    return () => clearInterval(timer)
  }, [])

  const clock = now.toLocaleTimeString('en-GB', { hour: '2-digit', minute: '2-digit' })

  return (
    <main className="desktop" style={{ backgroundImage: `url(${os('background.jpg')})` }}>
      <ul className="desktop-icons">
        {DESKTOP_ICONS.map((item) => (
          <li key={item.label} className="desktop-icon">
            <img src={os(item.icon)} alt="" draggable={false} />
            <span>{item.label}</span>
          </li>
        ))}
      </ul>

      <section className="window" aria-label="Browser">
        <header className="title-bar">
          <span className="title">Browser</span>
          <span className="window-controls">
            <button className="ctl" aria-label="Minimize">
              <img src={os('window/Glyph_Minimize.png')} alt="" />
            </button>
            <button className="ctl" aria-label="Maximize">
              <img src={os('window/Glyph_Maximize.png')} alt="" />
            </button>
            <button className="ctl ctl-close" aria-label="Close">
              <img src={os('window/Glyph_Close.png')} alt="" />
            </button>
          </span>
        </header>

        <div className="toolbar">
          <button className="tool" aria-label="Back">
            <img src={os('browser/Icon_Back.png')} alt="" />
          </button>
          <button className="tool" aria-label="Forward">
            <img src={os('browser/Icon_Forward.png')} alt="" />
          </button>
          <button className="tool" aria-label="Home">
            <img src={os('browser/Icon_Home.png')} alt="" />
          </button>
          <div className="address">ataernn.com</div>
          <button className="go" aria-label="Go">
            <img src={os('browser/Icon_Go.png')} alt="" />
          </button>
          <button className="tool" aria-label="Sound">
            <img src={os('browser/Icon_Sound.png')} alt="" />
          </button>
        </div>

        <div className="page">
          <iframe className="site-frame" src={SITE_URL} title="ataernn.com" tabIndex={-1} />
          <a
            className="site-link"
            href={SITE_URL}
            target="_blank"
            rel="noopener noreferrer"
            aria-label="Open ataernn.com in a new tab"
          />
        </div>
      </section>

      <nav className="taskbar">
        <button className="start-button">
          <img src={os('icons/PleaOS_Logo.svg')} alt="" />
          Start
        </button>

        <button className="task is-active">
          <img src={os('icons/Icon_Browser.png')} alt="" />
          <span>Browser</span>
        </button>

        <div className="notice" role="status">
          <span className="notice-title blink">UNDER CONSTRUCTION</span>
          <span className="notice-sub">Please check back later.</span>
        </div>

        <div className="tray">
          <img src={os('tray/Icon_Wifi3.png')} alt="Wi-Fi" />
          <img src={os('tray/Icon_Sound.png')} alt="Sound" />
          <img src={os('tray/Icon_WhiteBell.png')} alt="Notifications" />
          <time dateTime={now.toISOString()}>{clock}</time>
        </div>
      </nav>
    </main>
  )
}

export default App
