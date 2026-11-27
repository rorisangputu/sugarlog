import Link from "next/link";
import { getMessages } from "@/i18n";
import { AuthControls } from "@/components/auth/AuthControls";

export default function Home() {
  const t = getMessages("en").dashboard;

  return (
    <main className="mx-auto w-full max-w-5xl px-4 py-8 sm:px-6 lg:px-8">
      <header className="mb-12 flex items-center justify-between">
        <p className="font-semibold text-primary">Sugar Log</p>
        <AuthControls />
      </header>

      <section aria-labelledby="page-title">
        <h1
          id="page-title"
          className="text-3xl font-bold tracking-tight sm:text-4xl"
        >
          {t.title}
        </h1>

        <div className="mt-8 rounded-2xl border border-border bg-surface p-8 text-center">
          <h2 className="text-xl font-semibold">{t.emptyHeading}</h2>
          <p className="mt-2">{t.emptyDescription}</p>

          <Link
            href="/readings/new"
            className="mt-6 inline-flex min-h-11 items-center justify-center rounded-lg bg-primary px-6 py-3 font-semibold text-primary-foreground no-underline hover:opacity-90"
          >
            {t.addReading}
          </Link>
        </div>
      </section>
    </main>
  );
}
