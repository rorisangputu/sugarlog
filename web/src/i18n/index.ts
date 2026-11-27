import en from "./messages/en";

export const messages = { en } as const;

export type Locale = keyof typeof messages;

export function getMessages(locale: Locale = "en") {
  return messages[locale];
}
