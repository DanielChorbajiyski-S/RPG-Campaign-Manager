import { BrowserRouter, Navigate, Route, Routes } from 'react-router';
import { AppShell } from './components/app/AppShell';
import { LandingPage } from './pages/LandingPage';
import { BrowseCampaignsPage } from './pages/app/BrowseCampaignsPage';
import { CharacterSheetPage } from './pages/app/CharacterSheetPage';
import { CharactersPage } from './pages/app/CharactersPage';
import { MyCampaignsPage } from './pages/app/MyCampaignsPage';
import { NewCharacterPage } from './pages/app/NewCharacterPage';
import { NewCampaignPage } from './pages/app/NewCampaignPage';
import { ProfilePage } from './pages/app/ProfilePage';
import { LoginPage } from './pages/auth/LoginPage';
import { RegisterPage } from './pages/auth/RegisterPage';
import { SessionProvider } from './session/SessionProvider';
import { RequireActiveAccount, RequirePlayer, RequireSession, SignedOutOnly } from './session/routeGuards';
import { PROFILE_PATH } from './session/sessionContext';

function App() {
  return (
    <SessionProvider>
      <BrowserRouter>
        <Routes>
          {/* Signed-out pages. A signed-in user is sent to /campaigns. */}
          <Route
            path="/"
            element={
              <SignedOutOnly>
                <LandingPage />
              </SignedOutOnly>
            }
          />
          <Route
            path="/login"
            element={
              <SignedOutOnly>
                <LoginPage />
              </SignedOutOnly>
            }
          />
          <Route
            path="/register"
            element={
              <SignedOutOnly>
                <RegisterPage />
              </SignedOutOnly>
            }
          />

          {/* Signed-in pages, inside the navigation bar. */}
          <Route element={<RequireSession />}>
            <Route element={<AppShell />}>
              {/* Game pages: players only (admins and closing accounts see a notice). */}
              <Route element={<RequirePlayer />}>
                <Route path="/campaigns" element={<MyCampaignsPage />} />
                <Route path="/campaigns/new" element={<NewCampaignPage />} />
                <Route path="/campaigns/browse" element={<BrowseCampaignsPage />} />
                <Route path="/characters" element={<CharactersPage />} />
                <Route path="/characters/new" element={<NewCharacterPage />} />
                <Route path="/characters/:id" element={<CharacterSheetPage />} />
              </Route>

              {/* Own account: players and admins. */}
              <Route element={<RequireActiveAccount />}>
                <Route path={PROFILE_PATH} element={<ProfilePage />} />
              </Route>
            </Route>
          </Route>

          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </BrowserRouter>
    </SessionProvider>
  );
}

export default App;
