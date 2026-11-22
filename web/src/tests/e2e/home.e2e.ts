import AxeBuilder from "@axe-core/playwright";
import { expect, test } from "@playwright/test";

test("home page shows the empty state and add-reading action", async ({
  page,
}) => {
  await page.goto("/");

  await expect(
    page.getByRole("heading", { name: "Your glucose log" }),
  ).toBeVisible();

  await expect(
    page.getByRole("heading", { name: "No readings yet" }),
  ).toBeVisible();

  await expect(
    page.getByRole("link", { name: "Add a reading" }),
  ).toHaveAttribute("href", "/readings/new");
});

test("home page has no detected accessibility violations", async ({ page }) => {
  await page.goto("/");

  const results = await new AxeBuilder({ page }).analyze();

  expect(results.violations).toEqual([]);
});
