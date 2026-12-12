# CI en cada PR, dependencias sin vulnerabilidades y los registros de #21 a #23

11/12/2026 · rama `chore/ci-seguridad-y-registros` · PR: #24 · Sin decisiones nuevas: implementa el doc 06, 7.5

## Por qué

Lo que quedó pendiente del bloque 4, y los registros de cambios de #21, #22 y #23, que se mergearon antes de tenerlos. Identity tenía vulnerabilidades conocidas y nada lo avisaba, no había CI y `main` no tenía protección, aunque el README decía que sí.

## Qué cambia y dónde

- **Paquetes de Microsoft en 10.0.16** (Identity, EF Core y ASP.NET Core), y `dotnet-ef` también. Arreglan GHSA-47j5-f64q-w7xc (moderada) y GHSA-fq9x-gv3c-8fxr (alta). El modelo de EF Core no cambió.
- **El CLI de shadcn, en `devDependencies` del panel.** Solo se usa al compilar el CSS (`@import "shadcn/tailwind.css"`). Traía 5 vulnerabilidades, una crítica (`cross-spawn`), que no llegan al navegador.
- **`.github/workflows/ci.yml`**, en cada PR y en `main`:
  - `backend`: build, `dotnet format` y todos los tests, incluidos los de integración con Testcontainers.
  - `frontend`: lint, build y tests.
  - Los dos fallan si hay dependencias vulnerables: cualquier paquete de NuGet, incluidos los transitivos, y en el front, las de producción.
- **`apps/panel/.oxlintrc.json`:** apaga el aviso de Fast Refresh solo en `src/components/ui/`, porque los componentes de shadcn exportan sus variantes a propósito.
- **README («Convenciones»):** cómo es la regla que protege `main`.

## Decisiones

- El proyecto sigue en .NET 10, que es LTS: se descartó pasar a .NET 11 (11.0.1) para arreglar las vulnerabilidades.
- `pnpm audit` revisa solo lo de producción. Las herramientas de desarrollo dejarían la CI en rojo sin afectar lo que se publica.

## Cómo probarlo

- La CI del PR, en verde. Antes de subirla se simularon los dos jobs en contenedores Linux, y pasaron.
- `cd backend && dotnet list package --vulnerable --include-transitive`: ningún paquete vulnerable.
- `cd frontend && pnpm audit --prod` y `pnpm lint`: sin vulnerabilidades ni advertencias.
- **Proteger `main`** (después de mergear, porque pide los jobs de esta CI): en GitHub, **Settings › Rules › Rulesets › New branch ruleset**.
  - Target: la rama por defecto.
  - **Restrict deletions** y **Block force pushes**.
  - **Require a pull request before merging**, con 0 aprobaciones.
  - **Require status checks to pass**: `backend` y `frontend`.

## Riesgos y deuda

- Una corrida de los tests de integración falló entera al arrancar el SQL Server de Testcontainers, con tres SQL Server levantados en la PC. No se repitió. Si pasa en la CI, es lo primero que hay que mirar.
- Las acciones van fijadas por versión mayor (`@v7`), no por hash.
- Las dependencias de desarrollo siguen con vulnerabilidades conocidas.

## Fuera de alcance

- Dependabot (doc 06, 7.5).
- El bucket, el monitor externo y sacar el túnel: van al reabrir P-18 (D-61).
