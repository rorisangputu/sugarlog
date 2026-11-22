import Link from "next/link";
import { getMessages } from "@/i18n";

export default function NewReadingPage() {
  const t = getMessages("en").newReading;

  return (
    <main className="mx-auto w-full max-w-3xl px-4 py-8 sm:px-6 lg:px-8">
      <h1 className="text-3xl font-bold tracking-tight">{t.title}</h1>
      <p className="mt-4">{t.placeholder}</p>

      <Link
        href="/"
        className="mt-8 inline-flex min-h-11 items-center text-primary underline underline-offset-4"
      >
        {t.back}
      </Link>
    </main>
  );
}
