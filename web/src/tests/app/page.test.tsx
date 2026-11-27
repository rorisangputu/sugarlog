import { render, screen } from "@testing-library/react";
import { describe, expect, it } from "vitest";
import Home from "../../app/page";
import { vi } from "vitest";

vi.mock("@/components/auth/AuthControls", () => ({
  AuthControls: () => null,
}));

describe("home page", () => {
  it("shows the empty state and a labelled add-reading link", () => {
    render(<Home />);

    expect(
      screen.getByRole("heading", {
        level: 1,
        name: "Your glucose log",
      }),
    ).toBeInTheDocument();

    expect(
      screen.getByRole("heading", {
        level: 2,
        name: "No readings yet",
      }),
    ).toBeInTheDocument();

    expect(screen.getByRole("link", { name: "Add a reading" })).toHaveAttribute(
      "href",
      "/readings/new",
    );
  });
});
