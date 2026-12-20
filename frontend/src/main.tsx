import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './assets/styles/index.css'
import './assets/styles/App.css'
import App from './App.tsx'
import ResultStatusBanner from './context/ResultStatusProvider.tsx'

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <ResultStatusBanner>
      <App />
    </ResultStatusBanner>
  </StrictMode>
)