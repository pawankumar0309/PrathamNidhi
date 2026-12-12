# React Architecture & Coding Guidelines (`mpfsts-react`)

> **Stack:** React 19 + TypeScript (Strict) + Vite 8 + Tailwind CSS v4 + PrimeReact 10 + TanStack React Query v5 + React Hook Form + Joi + `i18next` + `oidc-client-ts`.

---

## 1. Folder & Modular Architecture

```text
src/
  config/         # 100% environment & route configuration (auth.ts, menu-routes.ts, errors.ts, initConfig.ts)
  services/       # Core singletons: ApiService, PubSubService, encryption, toast
  i18n/           # i18next setup + en/hi locale JSONs (zero hard-coded strings)
  shared/         # Reusable dumb UI components, hooks, validation & formatting utils
  types/          # Shared TypeScript .d.ts contracts
  anonymous/      # Public pages (Login, Callback, Profile)
  auth/
    AuthProvider.tsx
    components/   # RouteGuard, ValidationErrorModal
    layout/       # AppHeader, AppSidebar, AppFooter, SettingsDrawer
    features/
      <module>/   # Self-contained feature slice:
                  #   api.ts      (HTTP calls via ApiService)
                  #   hooks.ts    (React Query hooks)
                  #   schemas.ts  (Joi validation schemas)
                  #   components/ (Feature-specific UI)
                  #   pages/      (Route pages)
```

---

## 2. Config-Driven Rules (Everything Configurable)

1. **Environment Variables (`requireEnv` pattern):**
   - Read all URLs, OIDC authority, client IDs, timeouts, and feature flags via `requireEnv(import.meta.env.VITE_..., "VITE_...")` in `src/config/`.
   - **Never** hard-code API URLs, tenant IDs, or environment names inside components or feature `api.ts`.
2. **Routes, Menus & Permissions (`menu-routes.ts`):**
   - Every sidebar item, route path, and RBAC permission (`feature` + `action`) MUST live in `src/config/menu-routes.ts` and be enforced by `RouteGuard` + `hasPermission`.
3. **Query & Cache Config (`initConfig.ts`):**
   - Configure global `staleTime`, `retry`, and `refetchOnWindowFocus` centrally in `initConfig()`.

---

## 3. Code Quality, SOLID & the 15-Line Rule

1. **<= 15–20 Lines Per Function / Helper & <= 150 Lines Per File:**
   - Extract API mapping, form default builders, and formatting logic into small pure functions (`<= 15–20` lines excluding braces).
   - Keep `.tsx` pages and sub-components **<= 150 lines** (sub-components ideally **50–120 lines**) so every file fits on one screen and is easy to read.
   - Keep JSX components focused on rendering; move state/side-effects into custom hooks (`use<Feature>Form.ts`, `use<Feature>Query.ts`).
2. **SOLID in React:**
   - **SRP:** `api.ts` only fetches; `schemas.ts` only validates; `hooks.ts` only manages Query/Mutation state; `pages/` only composes UI.
   - **OCP / DIP:** Build generic shared components (`shared/components/forms/`, `grid/`) driven by props/config rather than `if/else` per feature.
3. **TypeScript Strictness (`tsconfig.app.json`):**
   - `strict: true`, `noUnusedLocals: true`, `noUnusedParameters: true`.
   - **Zero `any`** — define explicit interfaces in `src/types/` or `<module>/types.ts`.
   - **Never mutate GUID/UUID casing** (`.toLowerCase()` / `.toUpperCase()` on IDs is forbidden).

---

## 4. i18n, Forms & State Management

1. **Zero Hard-Coded UI Strings:**
   - Every label, placeholder, button, toast, table header, and validation message MUST use `useTranslation()` (`t("...")`) with matching keys in `english.json` and `hindi.json` (or module locale files).
2. **Form Validation (`react-hook-form` + `Joi`):**
   - Define every form schema in `<module>/schemas.ts` using `Joi` and `@hookform/resolvers/joi`.
   - Map server-side 400 validation errors uniformly via `useFormServerError`.
3. **Server State (`@tanstack/react-query`):**
   - Never store API responses in raw `useState` + `useEffect` when React Query handles caching, loading, error, and invalidation cleanly.

---

## 5. UI / UX & Accessibility (Mandatory Fix Area)

Every component PR MUST pass these a11y checks:
1. **Explicit Labels:** Every `<input>`, `<select>`, PrimeReact `Dropdown`/`InputText` MUST have a linked `<label htmlFor="...">` or `aria-label`.
2. **Keyboard Navigation:** All interactive elements must be reachable via `Tab`, activatable via `Enter`/`Space`, and modals/drawers closable via `Esc`. Never attach `onClick` to a plain `<div>` without `role="button"` + `tabIndex={0}` + `onKeyDown` (prefer `<button type="button">`).
3. **Color Contrast & States:** Maintain WCAG AA (`>= 4.5:1`) contrast; always render clear **Loading**, **Empty**, and **Error** states.

---

## 6. Pre-PR Verification Gate

```bash
npm run lint      # ESLint + Prettier (0 errors, 0 warnings)
npm run build     # tsc -b && vite build (0 TS errors)
npm audit --omit=dev
```


---

## 9. Indian Government GIGW 3.0 & WCAG 2.1 Level AA Accessibility (Mandatory)

- **Skip to Main Content**: Every layout must render a `.skip-to-content` link targeting `<main id="main-content" tabIndex={-1}>`.
- **Keyboard & Dropzone Parity**: Interactive non-button containers (e.g., file dropzones) must use `accessibleDropzoneProps(onActivate, ariaLabel)` (`role="button"`, `tabIndex={0}`, `Enter`/`Space` handling).
- **Live Announcements & Progress**: Use `useA11y().announce()` for route changes and async status; `ProgressBar` must expose `role="progressbar"` with `aria-valuenow`, `aria-valuemin`, and `aria-valuemax`.
- **Modals & Dropdowns**: Modals require `role="dialog"`, `aria-modal="true"`, and `aria-labelledby`; nav dropdowns require `aria-expanded`, `aria-haspopup="true"`, and `Escape` dismissal.
- **Lint & Test Gate**: `eslint-plugin-jsx-a11y` (`0` errors) and `05_AccessibilityGIGW.test.ts` (`axe-core` WCAG 2.1 AA) must pass before merge.
