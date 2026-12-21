# Las visitas

21/12/2026 · rama `feat/visitas` · PR: #42 · Decisiones: [D-74 y D-77](../05_Decisiones_Glosario_y_Pendientes.md), RN-BLG-14 y R-18

## Por qué

Los tatuadores quieren saber qué trabajos interesan, con un ojito como el de Instagram (D-74). Y más adelante, métricas: cuánta gente entra a su página, de dónde y desde qué app. Eso solo se puede ofrecer si se empieza a guardar ahora (D-77).

## Qué cambia y dónde

- **Base:** la migración `Visitas`, con dos tablas.
  - `Visitas`: una fila por visita a una publicación o a una página, con la fecha y la hora, el país y el origen. Nada de quién fue, ni la IP.
  - `ContadoresVisitas`: el total de cada publicación. Va aparte de ella para que una visita no le cambie la versión: si no, a quien la está editando le saltaría un conflicto.
- **Dominio** (`LectorDeVisitas`): dice si es un robot y lee el origen y el país.
- **Registrar** (`RegistrarVisita`, `RepositorioVisitas`): guarda la visita y suma al contador en una transacción de SQL, así varias a la vez cuentan todas.
- **Borrar las viejas** (`BorrarVisitasViejas`): al arrancar la API y una vez por día, las de más de `Visitas:MesesGuardadas`. El contador no baja.
- **API:** dos `POST` públicos, uno para la página y otro para la publicación. No vacían la caché del sitio (`ConservaCacheSitio`) y tienen un límite por IP (`Visitas:MaximoPorMinuto`).
- **Sitio** (`lib/visitas.ts`, `components/Visitas.tsx`): cuenta una vez por navegador cada 24 horas, y lo recuerda en `localStorage`. El ojito va en Trabajos, en el Blog y en el detalle, desde la primera visita. **Compartir** manda el link sin `?de=…`, para no contar mal a quien lo recibe.
- **Panel:** el número en cada publicación, también si es 0.
- **Además:** el comienzo del texto en la lista del Blog salía con los asteriscos de la negrita (D-72).

## Decisiones

- Suma D-77, implementa RN-BLG-14 y cierra R-18.
- Descartados: un total sin registros, que no permite métricas, y un total por día, que no dice desde dónde llegaron.

## Cómo probarlo

`dotnet test` en `backend/` y `pnpm test` en `frontend/`. Con Docker, `deploy/tato.sh actualizar` aplica la migración. Después, abrí una publicación desde el celular: en un minuto aparece el ojito. Lo guardado se ve con `SELECT * FROM Visitas`.

## Riesgos y deuda

- **WhatsApp casi nunca avisa** que el link viene de ahí: esas visitas quedan como Directo, salvo que el link lleve `?de=wsp`. Todavía no hay un botón que arme esos links.
- **El número se puede inflar a propósito,** por ejemplo en modo incógnito. El límite por IP lo frena, pero no lo impide: evitarlo exigiría identificar al visitante, y D-74 lo descarta.
- **Las visitas propias cuentan,** una vez por día: el sitio no sabe quién tiene sesión en el panel.
- **Comparar un año con otro no se va a poder,** por el borrado. Si hace falta, hay que guardar un resumen por mes antes de junio de 2027, cuando se borren las primeras.

## Fuera de alcance

- La pantalla de métricas: después de la versión 1 (doc 07, 3.2). Conviene mostrar totales por día: con pocas visitas, la hora y el país pueden delatar a alguien.
