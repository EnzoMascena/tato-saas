# La negrita y la cursiva

20/12/2026 · rama `feat/formato-texto` · PR: #39 · Decisiones: [D-72](../05_Decisiones_Glosario_y_Pendientes.md) y RN-BLG-17

## Por qué

El estudio y sus clientes escriben como en WhatsApp, con `*negrita*` y `_cursiva_`, y en el sitio esas marcas se veían tal cual. Es el segundo bloque de la ampliación de la versión 1 (D-71).

## Qué cambia y dónde

- **La regla de las marcas:** una marca cuenta si va pegada al texto, en el borde de una palabra y en un mismo renglón. Así `@juan_perez_tattoo` o `2*3*4` quedan como están, y `*_las dos_*` lleva las dos. Está dos veces, con los mismos casos de prueba:
  - en el dominio, `FormatoTexto.SinMarcas`, que las saca;
  - en el sitio, `TextoConFormato`, que las muestra.
- **Sitio** (`components/TextoConFormato.tsx`): muestra la negrita y la cursiva en la bio, el «Sobre», los horarios y el texto de cada publicación. Arma elementos de React, nunca HTML, así un texto no puede meter código. La ubicación, los títulos y los nombres quedan sin formato.
- **Vista previa de los links** (`SitioController`): la descripción sale sin las marcas.
- **Panel** (`components/BotonesFormato.tsx`, `lib/formato.ts`): botones **Negrita** y **Cursiva** en cada texto largo.
  - Con texto elegido, ponen las marcas alrededor y lo dejan elegido. Los espacios de los bordes quedan afuera, porque una marca pegada a un espacio no cuenta.
  - Sin texto elegido, ponen las dos marcas y dejan el cursor en el medio.
- **Base y API:** nada cambia. Se guarda texto común, con el mismo límite de caracteres.

## Decisiones

- Usa D-72. La regla de las marcas quedó escrita en RN-BLG-17.
- En el sitio, el borde del comienzo de una marca se controla a mano, sin el atajo de las expresiones regulares para mirar lo anterior (lookbehind): los iPhone con iOS anterior al 16.4 no lo entienden, y el sitio entero dejaría de cargar en esos celulares.
- Descartados: el tachado y el monoespaciado de WhatsApp, porque D-72 pide solo negrita y cursiva.

## Cómo probarlo

```bash
cd backend && dotnet test
cd ../frontend && pnpm test
```

En el panel, elegí una palabra del texto de una publicación, tocá **Negrita**, guardá y abrila en el sitio. La vista previa del link (por ejemplo, al pegarlo en WhatsApp) muestra el texto sin los asteriscos.

## Riesgos y deuda

- La regla está dos veces, en C# y en TypeScript. Si cambia, hay que cambiar las dos y sus casos de prueba, que son los mismos.
- En el panel, los textos se ven con las marcas, sin formato. Es donde se escriben.
