# La ampliación de la versión 1

17/12/2026 · rama `docs/ampliacion-version-1` · PR: #36 · Decisiones: [D-69 a D-76](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

Con lo planeado al principio ya andando, se definió qué le falta para poder vendérselo a los tatuadores: el usuario y el diseño a medida de su página son el producto. Estas decisiones amplían la versión 1 (D-71) antes de la prueba con el estudio piloto. Solo cambian los docs: el código llega en un bloque por cada una.

## Qué cambia y dónde

- **Doc 05:** las decisiones D-69 a D-76, P-29 resuelto, P-31 nuevo (precios y cobro) y cinco términos en el glosario.
- **Doc 07:** las mismas decisiones, el alcance de la versión 1 (3.1 y 3.2), las páginas, los permisos, el contenido, el sitio y el panel marcados como pendientes donde cambian, las reglas RN-BLG-14 a RN-BLG-18 y el plan (sección 11).
- **Doc 04:** los puntos del modelo R-17 a R-20, y R-14 definido por D-70.
- **Doc 01:** el modelo de negocio de la versión 1.
- **Doc 09 y README:** el estado, los riesgos y los próximos pasos.

## Decisiones

- **D-69, suspensión:** quien no paga el mantenimiento no puede entrar al panel, y su página sigue visible. Se puede endurecer después y ocultarla también.
- **D-70, temas a medida:** cada página tiene su diseño, hecho con su dueño, que cambia el aspecto y no la estructura. Actualiza D-49.
- **D-71, la ampliación:** el orden es comandos de consola, formato, mapa, visitas, suspensión, tatuadores en varios estudios y temas.
- **D-72, formato:** negrita y cursiva como en WhatsApp. Se descartó un editor tipo Word.
- **D-73, mapa:** un link de Google Maps por página, con vista previa; los artistas también tienen ubicación y horarios. Se descartó OpenStreetMap.
- **D-74, visitas:** públicas, una por navegador cada 24 horas, sin datos personales. Se descartó contar personas.
- **D-75, tatuadores en varios estudios:** la cuenta y la página del tatuador son suyas; se suma a un estudio con una invitación; los trabajos del estudio llevan su crédito.
- **D-76, cuentas:** las crea el desarrollador por consola, sin registro abierto; se vende el usuario (pago inicial y mantenimiento) y el diseño a medida.

## Riesgos y deuda

- La ampliación corre la versión 1 varias semanas. El estudio piloto puede cargar su contenido mientras tanto.
- D-75 cambia el aislamiento por estudio (D-42): es lo más riesgoso, así que se diseña el modelo antes del código (R-17) y va después de lo chico.
- Los precios y la forma de cobro (P-31) tienen que estar antes de empezar a cobrar.

## Fuera de alcance

- El código de cada decisión: un bloque por cada una, en el orden de D-71.
- El registro abierto, con mails, moderación y política de privacidad: después de la versión 1 (D-76).
