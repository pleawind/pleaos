import { useEffect, useState } from 'react'
import './App.css'

const os = (path: string) => `${import.meta.env.BASE_URL}os/${path}`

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
  const address = window.location.host || 'localhost'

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
          <div className="address">{address}</div>
          <button className="go" aria-label="Go">
            <img src={os('browser/Icon_Go.png')} alt="" />
          </button>
          <button className="tool" aria-label="Sound">
            <img src={os('browser/Icon_Sound.png')} alt="" />
          </button>
        </div>

        <div className="page">
          <div className="site">
            <ConeIcon />

            <h1 className="blink">UNDER CONSTRUCTION</h1>

            <BarrierIcon />

            <p className="main-message">
              I'm working on improving the simulation.
            </p>
            <p className="sub-message">Please check back later.</p>

            <div className="progress-track" role="progressbar" aria-label="Website construction progress">
              <div className="progress-fill" />
            </div>

            <p className="footer-message">Thank you for your patience!</p>
            <p className="site-footer">
              PleaOS · © {now.getFullYear()} - All
              rights reserved
            </p>
          </div>
        </div>
      </section>

      <nav className="taskbar">
        <button className="start-button">
          <img src={os('icons/Icon_StartButton.png')} alt="" />
          Start
        </button>

        <button className="task is-active">
          <img src={os('icons/Icon_Browser.png')} alt="" />
          <span>Browser</span>
        </button>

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

function ConeIcon() {
  return (
    <svg className="cone" width="44" height="44" viewBox="0 0 32 32" aria-hidden="true">
      <path d="M13.5 3h5l7 23h-19z" fill="#ff7a12" stroke="#a5420a" strokeLinejoin="round" />
      <path d="M11.7 11h8.6l1.5 5h-11.6zM9.3 19h13.4l1.4 4.5H7.9z" fill="#fff" />
      <rect x="3" y="26" width="26" height="3.5" rx="1" fill="#3a3a3a" />
    </svg>
  )
}

function BarrierIcon() {
  return (
    <svg className="barrier" width="120" height="78" viewBox="0 0 120 78" aria-hidden="true">
      <defs>
        <pattern
          id="hazard"
          width="16"
          height="16"
          patternUnits="userSpaceOnUse"
          patternTransform="rotate(45)"
        >
          <rect width="8" height="16" fill="#f5c400" />
          <rect x="8" width="8" height="16" fill="#1d1d1d" />
        </pattern>
      </defs>
      <rect x="18" y="38" width="6" height="36" fill="#7b7b7b" />
      <rect x="96" y="38" width="6" height="36" fill="#7b7b7b" />
      <rect x="10" y="70" width="22" height="6" rx="1" fill="#555" />
      <rect x="88" y="70" width="22" height="6" rx="1" fill="#555" />
      <rect x="4" y="22" width="112" height="18" rx="2" fill="url(#hazard)" stroke="#1d1d1d" strokeWidth="1.5" />
      <rect x="4" y="48" width="112" height="12" rx="2" fill="url(#hazard)" stroke="#1d1d1d" strokeWidth="1.5" />
      <circle className="lamp" cx="21" cy="14" r="6" fill="#ff9a1a" stroke="#8a4a00" />
      <circle className="lamp lamp-b" cx="99" cy="14" r="6" fill="#ff9a1a" stroke="#8a4a00" />
      <rect x="18" y="18" width="6" height="4" fill="#555" />
      <rect x="96" y="18" width="6" height="4" fill="#555" />
    </svg>
  )
}

export default App
