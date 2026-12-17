import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { applyPalette } from './theme/palette';
import { applyShape } from './theme/shape';
import './index.css';
import App from './App.tsx';

applyPalette();
applyShape();

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
