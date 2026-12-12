/** La página o la publicación no existe, o no se ve: la API no distingue (doc 07, 7). */
export function NoExiste() {
  return (
    <main className="mx-auto max-w-[960px] px-6 py-16 text-center">
      <h1 className="text-xl font-semibold">Esta página no existe</h1>
      <p className="mt-2 text-muted-foreground">Puede que el link esté mal escrito o que ya no esté publicada.</p>
    </main>
  )
}
